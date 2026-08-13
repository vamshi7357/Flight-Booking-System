using Auth.Model;

namespace Auth.Repository;

public interface IUserRepository
{
    Task<User?> GetByUsernameOrEmailAsync(string usernameOrEmail);
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(string userName, string email);
    Task AddAsync(User user);
    Task SaveAsync();
    Task<List<User>> GetAllAsync();
}
