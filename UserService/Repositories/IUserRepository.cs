using UserService.Models;

namespace UserService.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<(IEnumerable<User> Users, int Total)> GetPagedAsync(int page, int pageSize);
    Task<bool> ExistsByEmailAsync(string email, Guid? excludeId = null);
}
