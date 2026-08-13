using Auth.Data;
using Auth.Model;

namespace Auth.Repository;

public class RoleRepository : IRoleRepository
{
    private readonly AuthDbContext _db;

    public RoleRepository(AuthDbContext db)
    {
        _db = db;
    }

    public async Task<Role?> GetByIdAsync(int roleId) =>
        await _db.Roles.FindAsync(roleId);
}
