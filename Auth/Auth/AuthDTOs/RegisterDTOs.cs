using System.ComponentModel.DataAnnotations;

namespace Auth.AuthDTOs;

public class RegisterRequest
{
    [Required(ErrorMessage = "Username is required.")]
    [RegularExpression(@"^[a-zA-Z]{4}[a-zA-Z0-9_-]{0,16}$",
        ErrorMessage = "Username must start with 4 letters and be 4-20 characters long.")]
    public required string UserName { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    public required string Email { get; set; }

    [Required(ErrorMessage = "Password is required.")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
        ErrorMessage = "Password must have at least 8 characters, one uppercase, one lowercase, one number and one special character.")]
    public required string Password { get; set; }

    [Required(ErrorMessage = "Confirm password is required.")]
    [Compare("Password", ErrorMessage = "Passwords do not match.")]
    public required string ConfirmPassword { get; set; }

    [Required(ErrorMessage = "Phone number is required.")]
    [RegularExpression(@"^[6-9]\d{9}$",
        ErrorMessage = "Phone number must be 10 digits and start with 6, 7, 8 or 9.")]
    public required string Phone { get; set; }

    [Range(1, 2, ErrorMessage = "Invalid RoleId. Use 1 for Admin or 2 for User.")]
    public int RoleId { get; set; } = 2;
}
