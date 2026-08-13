using Auth.AuthDTOs;
using Auth.AuthServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Shared.Exceptions;

namespace Auth.Controller;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        ValidateModelState();

        if (request.RoleId != 1 && request.RoleId != 2)
            throw new ValidationException("Invalid RoleId. Use 1 for Admin or 2 for User.");

        if (request.Password != request.ConfirmPassword)
            throw new ValidationException("Passwords do not match.");

        var success = await _authService.RegisterAsync(request.UserName, request.Email, request.Password, request.Phone, request.RoleId);
        if (!success) 
            throw new BusinessException("Username or email already exists.");

        var message = request.RoleId == 1 ? "Admin registered successfully." : "User registered successfully.";
        return Ok(new { message });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        ValidateModelState();

        var (token, role) = await _authService.LoginAsync(request.UserNameOrEmail, request.Password);
        if (token == null) 
            throw new UnauthorizedException("Invalid username/email or password.");

        var message = role == "Admin" ? "Admin login successfully." : "User login successfully.";
        return Ok(new { message, token });
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        ValidateModelState();

        if (request.NewPassword != request.ConfirmNewPassword)
            throw new ValidationException("New passwords do not match.");

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var success = await _authService.ChangePasswordAsync(userId, request.CurrentPassword, request.NewPassword);
        if (!success) 
            throw new UnauthorizedException("Current password is incorrect.");

        return Ok(new { message = "Password changed successfully." });
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
    {
        ValidateModelState();

        var success = await _authService.ForgotPasswordAsync(request.Email);
        if (!success) 
            throw new NotFoundException("No account found with this email address.");

        return Ok(new { message = "Password reset token has been sent to your email." });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
    {
        ValidateModelState();

        if (request.NewPassword != request.ConfirmNewPassword)
            throw new ValidationException("Passwords do not match.");

        var success = await _authService.ResetPasswordAsync(request.Email, request.Token, request.NewPassword);
        if (!success) 
            throw new UnauthorizedException("Invalid or expired reset token.");

        return Ok(new { message = "Password reset successfully." });
    }
    
    [HttpGet("users/Admin")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _authService.GetAllUsersAsync();
        return Ok(users);
    }

    private void ValidateModelState()
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            throw new ValidationException(string.Join("; ", errors));
        }
    }
}
