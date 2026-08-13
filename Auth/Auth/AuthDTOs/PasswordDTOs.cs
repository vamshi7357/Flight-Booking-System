using System.ComponentModel.DataAnnotations;

namespace Auth.AuthDTOs;

public class ChangePasswordRequest
{
    [Required]
    public required string CurrentPassword { get; set; }

    [Required]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
        ErrorMessage = "Password must have at least 8 characters, one uppercase, one lowercase, one number and one special character.")]
    public required string NewPassword { get; set; }

    [Required]
    public required string ConfirmNewPassword { get; set; }
}

public class ForgotPasswordRequest
{
    [Required, EmailAddress]
    public required string Email { get; set; }
}

public class ResetPasswordRequest
{
    [Required, EmailAddress]
    public required string Email { get; set; }

    [Required]
    public required string Token { get; set; }

    [Required]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
        ErrorMessage = "Password must have at least 8 characters, one uppercase, one lowercase, one number and one special character.")]
    public required string NewPassword { get; set; }

    [Required]
    public required string ConfirmNewPassword { get; set; }
}
