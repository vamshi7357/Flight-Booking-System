using Auth.Data;
using Auth.Model;
using Microsoft.EntityFrameworkCore;

namespace Auth.Repository;

public class UserRepository : IUserRepository
{
    private readonly AuthDbContext _db;

    public UserRepository(AuthDbContext db)
    {
        _db = db;
    }

    public async Task<User?> GetByUsernameOrEmailAsync(string usernameOrEmail) =>
        await _db.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.UserName == usernameOrEmail || u.Email == usernameOrEmail);

    public async Task<User?> GetByEmailAsync(string email) =>
        await _db.Users.FirstOrDefaultAsync(u => u.Email == email);

    public async Task<User?> GetByIdAsync(int id) =>
        await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.UserId == id);

    public async Task<bool> ExistsAsync(string userName, string email) =>
        await _db.Users.AnyAsync(u => u.UserName == userName || u.Email == email);

    public async Task AddAsync(User user) =>
        await _db.Users.AddAsync(user);

    public async Task SaveAsync() =>
        await _db.SaveChangesAsync();

    public async Task<List<User>> GetAllAsync() =>
        await _db.Users.Include(u => u.Role).ToListAsync();
}
