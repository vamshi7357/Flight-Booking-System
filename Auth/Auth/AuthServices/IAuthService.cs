namespace Auth.AuthServices;

public interface IAuthService
{
    Task<(string? Token, string? Role)> LoginAsync(string userNameOrEmail, string password);
    Task<bool> RegisterAsync(string userName, string email, string password, string phone, int roleId);
    Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
    Task<bool> ForgotPasswordAsync(string email);
    Task<bool> ResetPasswordAsync(string email, string token, string newPassword);
    Task<List<Auth.AuthDTOs.UserResponseDto>> GetAllUsersAsync();
}
