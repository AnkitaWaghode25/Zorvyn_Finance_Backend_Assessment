namespace UserService.DTOs;

public record CreateUserDto(string FullName, string Email, string Password, string Role);

public record UpdateUserDto(string? FullName, string? Email);

public record AssignRoleDto(string Role);

public record UpdateStatusDto(bool IsActive);

public record UserResponseDto(Guid Id, string FullName, string Email, string Role, bool IsActive, DateTime CreatedAt);

public record PagedResponseDto<T>(IEnumerable<T> Data, int TotalCount, int Page, int PageSize, int TotalPages);
