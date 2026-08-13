using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Auth.AuthDTOs;
using Auth.Model;
using Auth.Repository;
using MailKit.Net.Smtp;
using MimeKit;
using Microsoft.IdentityModel.Tokens;

namespace Auth.AuthServices;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepo;
    private readonly IRoleRepository _roleRepo;
    private readonly IConfiguration _config;

    private static readonly Regex EmailRegex =
        new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

    public AuthService(IUserRepository userRepo, IRoleRepository roleRepo, IConfiguration config)
    {
        _userRepo = userRepo;
        _roleRepo = roleRepo;
        _config = config;
    }

    // REGISTER: validate -> check duplicate -> hash password -> save
    public async Task<bool> RegisterAsync(string userName, string email, string password, string phone, int roleId)
    {
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(email)
            || string.IsNullOrWhiteSpace(password))
            return false;

        var sanitizedUserName = userName.Trim();
        var sanitizedEmail = email.Trim().ToLowerInvariant();

        if (sanitizedUserName.Length > 100 || sanitizedEmail.Length > 256)
            return false;

        if (!EmailRegex.IsMatch(sanitizedEmail))
            return false;

        // Validate roleId exists via RoleRepository
        var role = await _roleRepo.GetByIdAsync(roleId);
        if (role == null) return false;

        // Check duplicate via UserRepository
        if (await _userRepo.ExistsAsync(sanitizedUserName, sanitizedEmail))
            return false;

        var user = new User
        {
            UserName = sanitizedUserName,
            Email = sanitizedEmail,
            Password = BCrypt.Net.BCrypt.HashPassword(password),
            Phone = phone,
            RoleId = roleId,
            CreatedDate = DateTime.UtcNow,
            Role = role
        };

        await _userRepo.AddAsync(user);
        await _userRepo.SaveAsync();
        return true;
    }

    // LOGIN: find user → verify password → return JWT + role
    public async Task<(string? Token, string? Role)> LoginAsync(string userNameOrEmail, string password)
    {
        if (string.IsNullOrWhiteSpace(userNameOrEmail) || string.IsNullOrWhiteSpace(password))
            return (null, null);

        var sanitized = userNameOrEmail.Trim();

        // Fetch user via UserRepository
        var user = await _userRepo.GetByUsernameOrEmailAsync(sanitized);

        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.Password))
            return (null, null);

        return (GenerateToken(user), user.Role?.RoleName);
    }

    // CHANGE PASSWORD: verify current → hash new → save
    public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        if (string.IsNullOrWhiteSpace(currentPassword) || string.IsNullOrWhiteSpace(newPassword))
            return false;

        var user = await _userRepo.GetByIdAsync(userId);
        if (user == null || !BCrypt.Net.BCrypt.Verify(currentPassword, user.Password))
            return false;

        user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
        await _userRepo.SaveAsync();
        return true;
    }

    // FORGOT PASSWORD: generate token → store in DB → send via SMTP
    public async Task<bool> ForgotPasswordAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;

        var sanitizedEmail = email.Trim().ToLowerInvariant();
        if (!EmailRegex.IsMatch(sanitizedEmail)) return false;

        var user = await _userRepo.GetByEmailAsync(sanitizedEmail);
        if (user == null) return false;

        var token = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        user.PasswordResetToken = token;
        user.PasswordResetTokenExpiry = DateTime.UtcNow.AddMinutes(15);
        await _userRepo.SaveAsync();

        await SendResetEmailAsync(sanitizedEmail, token);
        return true;
    }

    // RESET PASSWORD: validate token + expiry → hash new password → clear token
    public async Task<bool> ResetPasswordAsync(string email, string token, string newPassword)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(token)
            || string.IsNullOrWhiteSpace(newPassword))
            return false;

        var sanitizedEmail = email.Trim().ToLowerInvariant();
        var user = await _userRepo.GetByEmailAsync(sanitizedEmail);
        if (user == null
            || user.PasswordResetToken != token
            || user.PasswordResetTokenExpiry < DateTime.UtcNow)
            return false;

        user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
        user.PasswordResetToken = null;
        user.PasswordResetTokenExpiry = null;
        await _userRepo.SaveAsync();
        return true;
    }

    // GET ALL USERS: admin only — returns safe user data without passwords
    public async Task<List<UserResponseDto>> GetAllUsersAsync()
    {
        var users = await _userRepo.GetAllAsync();
        return users.Select(u => new UserResponseDto
        {
            UserId = u.UserId,
            UserName = u.UserName,
            Email = u.Email,
            Phone = u.Phone,
            Role = u.Role?.RoleName ?? string.Empty,
            CreatedDate = u.CreatedDate
        }).ToList();
    }

    // SMTP: connect to mail server and send reset token email
    private async Task SendResetEmailAsync(string toEmail, string token)
    {
        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(_config["Mail:From"]!));
        message.To.Add(MailboxAddress.Parse(toEmail));
        message.Subject = "Password Reset Request";
        message.Body = new TextPart("plain")
        {
            Text = $"Your password reset token is:\n\n{token}\n\nThis token expires in 15 minutes.\n\nIf you did not request this, please ignore this email."
        };

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_config["Mail:Host"]!, int.Parse(_config["Mail:Port"]!), false);
        await smtp.AuthenticateAsync(_config["Mail:Username"]!, _config["Mail:Password"]!);
        await smtp.SendAsync(message);
        await smtp.DisconnectAsync(true);
    }

    // JWT: build and sign token with user claims
    private string GenerateToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()),
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role?.RoleName ?? string.Empty)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(double.TryParse(_config["Jwt:ExpiryMinutes"], out var expiry) ? expiry : 60),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
