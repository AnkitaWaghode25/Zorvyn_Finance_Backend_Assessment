namespace AuthService.DTOs;

public record RegisterDto(string FullName, string Email, string Password);

public record LoginDto(string Email, string Password);

public record RegisterResponseDto(Guid Id, string FullName, string Email, string Role, DateTime CreatedAt);

public record AuthResponseDto(string Token, DateTime ExpiresAt, UserDto User);

public record UserDto(Guid Id, string FullName, string Email, string Role);
