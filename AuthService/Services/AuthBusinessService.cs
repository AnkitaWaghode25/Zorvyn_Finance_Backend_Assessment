using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AuthService.DTOs;
using AuthService.Exceptions;
using AuthService.Models;
using AuthService.Repositories;
using Microsoft.IdentityModel.Tokens;

namespace AuthService.Services;

public class AuthBusinessService(IUserRepository userRepository, IConfiguration config, ILogger<AuthBusinessService> logger)
{
    public async Task<RegisterResponseDto> RegisterAsync(RegisterDto dto)
    {
        if (await userRepository.ExistsByEmailAsync(dto.Email))
            throw new InvalidOperationException("Email already exists.");

        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = "Viewer"
        };

        await userRepository.AddAsync(user);
        await userRepository.SaveChangesAsync();
        logger.LogInformation("User registered: {Email}", user.Email);

        return new RegisterResponseDto(user.Id, user.FullName, user.Email, user.Role, user.CreatedAt);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await userRepository.GetByEmailAsync(dto.Email)
            ?? throw new InvalidCredentialsException();

        if (!user.IsActive)
            throw new AccountInactiveException();

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            logger.LogWarning("Failed login attempt for {Email}", dto.Email);
            throw new InvalidCredentialsException();
        }

        logger.LogInformation("User logged in: {Email}", user.Email);
        var (token, expiry) = GenerateJwt(user);
        return new AuthResponseDto(token, expiry, new UserDto(user.Id, user.FullName, user.Email, user.Role));
    }

    private (string token, DateTime expiry) GenerateJwt(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var expiry = DateTime.UtcNow.AddHours(8);

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims:
            [
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role),
                new Claim("fullName", user.FullName)
            ],
            expires: expiry,
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        );

        return (new JwtSecurityTokenHandler().WriteToken(token), expiry);
    }
}
