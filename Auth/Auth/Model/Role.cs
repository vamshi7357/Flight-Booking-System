using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Auth.Model;

public class Role
{
    [Key]
    public int RoleId { get; set; }

    public required string RoleName { get; set; }

    public ICollection<User> Users { get; set; } = new List<User>();
}
