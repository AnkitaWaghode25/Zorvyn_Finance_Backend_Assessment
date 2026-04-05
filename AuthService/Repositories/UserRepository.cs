using AuthService.Data;
using AuthService.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Repositories;

public class UserRepository(AuthDbContext db) : IUserRepository
{
    public async Task<User?> GetByIdAsync(Guid id) => await db.Users.FindAsync(id);

    public async Task<IEnumerable<User>> GetAllAsync() => await db.Users.ToListAsync();

    public async Task<User?> GetByEmailAsync(string email) =>
        await db.Users.FirstOrDefaultAsync(u => u.Email == email);

    public async Task<bool> ExistsByEmailAsync(string email) =>
        await db.Users.AnyAsync(u => u.Email == email);

    public async Task AddAsync(User entity) => await db.Users.AddAsync(entity);

    public async Task SaveChangesAsync() => await db.SaveChangesAsync();
}
