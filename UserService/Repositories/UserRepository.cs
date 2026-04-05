using Microsoft.EntityFrameworkCore;
using UserService.Data;
using UserService.Models;

namespace UserService.Repositories;

public class UserRepository(UserDbContext db) : IUserRepository
{
    public async Task<User?> GetByIdAsync(Guid id) => await db.Users.FindAsync(id);

    public async Task<IEnumerable<User>> GetAllAsync() => await db.Users.ToListAsync();

    public async Task<(IEnumerable<User> Users, int Total)> GetPagedAsync(int page, int pageSize)
    {
        var total = await db.Users.CountAsync();
        var users = await db.Users
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        return (users, total);
    }

    public async Task<bool> ExistsByEmailAsync(string email, Guid? excludeId = null) =>
        await db.Users.AnyAsync(u => u.Email == email && (excludeId == null || u.Id != excludeId));

    public async Task AddAsync(User entity) => await db.Users.AddAsync(entity);

    public Task DeleteAsync(User entity)
    {
        db.Users.Remove(entity);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync() => await db.SaveChangesAsync();
}
