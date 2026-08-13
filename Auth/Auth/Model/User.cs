using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Auth.Model;

public class User
{
    [Key]
    public int UserId { get; set; }

    [RegularExpression(@"^[a-zA-Z]{4}[a-zA-Z0-9_-]{0,16}$",
        ErrorMessage = "Username must start with 4 letters and be 4-20 characters long.")]

    public required string UserName { get; set; }

    [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
        ErrorMessage = "Invalid email format")]
    public required string Email { get; set; }
    
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
           ErrorMessage ="Password should have atleast 8 chars, one uppercase, one lowercase, one number and one special character")]

    public required string Password { get; set; }

    [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Phone must be 10 digits and start with 6, 7, 8 or 9.")]
    public required string Phone { get; set; }

    public int RoleId { get; set; }

    public DateTime CreatedDate { get; set; }

    public string? PasswordResetToken { get; set; }

    public DateTime? PasswordResetTokenExpiry { get; set; }

    [ForeignKey("RoleId")]
    public required Role Role { get; set; }
}
