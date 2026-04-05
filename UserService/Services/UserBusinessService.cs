using UserService.DTOs;
using UserService.Models;
using UserService.Repositories;

namespace UserService.Services;

public class UserBusinessService(IUserRepository userRepository, ILogger<UserBusinessService> logger)
{
    public async Task<PagedResponseDto<UserResponseDto>> GetAllAsync(int page, int pageSize)
    {
        var (users, total) = await userRepository.GetPagedAsync(page, pageSize);
        return new PagedResponseDto<UserResponseDto>(
            users.Select(ToDto),
            total, page, pageSize,
            (int)Math.Ceiling(total / (double)pageSize));
    }

    public async Task<UserResponseDto> GetByIdAsync(Guid id)
    {
        var user = await userRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"User {id} not found.");
        return ToDto(user);
    }

    public async Task<UserResponseDto> CreateAsync(CreateUserDto dto)
    {
        if (await userRepository.ExistsByEmailAsync(dto.Email))
            throw new InvalidOperationException("Email already exists.");

        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = dto.Role
        };

        await userRepository.AddAsync(user);
        await userRepository.SaveChangesAsync();
        logger.LogInformation("User created: {Email} with role {Role}", user.Email, user.Role);
        return ToDto(user);
    }

    public async Task<UserResponseDto> UpdateAsync(Guid id, UpdateUserDto dto)
    {
        var user = await userRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"User {id} not found.");

        if (dto.FullName != null) user.FullName = dto.FullName;
        if (dto.Email != null)
        {
            if (await userRepository.ExistsByEmailAsync(dto.Email, id))
                throw new InvalidOperationException("Email already in use.");
            user.Email = dto.Email;
        }

        user.UpdatedAt = DateTime.UtcNow;
        await userRepository.SaveChangesAsync();
        logger.LogInformation("User updated: {Id}", id);
        return ToDto(user);
    }

    public async Task UpdateStatusAsync(Guid id, bool isActive)
    {
        var user = await userRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"User {id} not found.");
        user.IsActive = isActive;
        user.UpdatedAt = DateTime.UtcNow;
        await userRepository.SaveChangesAsync();
        logger.LogInformation("User {Id} status set to {IsActive}", id, isActive);
    }

    public async Task AssignRoleAsync(Guid id, string role)
    {
        var user = await userRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"User {id} not found.");
        user.Role = role;
        user.UpdatedAt = DateTime.UtcNow;
        await userRepository.SaveChangesAsync();
        logger.LogInformation("User {Id} role assigned to {Role}", id, role);
    }

    public async Task DeleteAsync(Guid id)
    {
        var user = await userRepository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"User {id} not found.");
        await userRepository.DeleteAsync(user);
        await userRepository.SaveChangesAsync();
        logger.LogInformation("User deleted: {Id}", id);
    }

    private static UserResponseDto ToDto(User u) =>
        new(u.Id, u.FullName, u.Email, u.Role, u.IsActive, u.CreatedAt);
}
