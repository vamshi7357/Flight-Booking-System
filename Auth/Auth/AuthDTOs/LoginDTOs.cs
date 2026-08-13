using System.ComponentModel.DataAnnotations;

namespace Auth.AuthDTOs;

public class LoginRequest
{
    [Required]
    public required string UserNameOrEmail { get; set; }
    
    [Required]
    public required string Password { get; set; }
}