using Auth.Model;

namespace Auth.Repository;

public interface IRoleRepository
{
    Task<Role?> GetByIdAsync(int roleId);
}
