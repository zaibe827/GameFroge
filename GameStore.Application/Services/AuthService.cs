using GameStore.Application.Dtos;
using GameStore.Application.Interfaces;
using GameStore.Domain.Entities;

namespace GameStore.Application.Services;

public class AuthService(
    IUserRepository userRepository,
    ITokenService tokenService,
    IPasswordHasher passwordHasher) : IAuthService
{
    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken = default)
    {
        if (await userRepository.GetByUsernameAsync(dto.Username, cancellationToken) is not null)
            throw new InvalidOperationException("Username is already taken.");

        if (await userRepository.GetByEmailAsync(dto.Email, cancellationToken) is not null)
            throw new InvalidOperationException("Email is already registered.");

        var user = new User
        {
            Username = dto.Username.Trim(),
            Email = dto.Email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHasher.Hash(dto.Password),
            Role = "User"
        };

        var created = await userRepository.AddAsync(user, cancellationToken);
        var token = tokenService.GenerateToken(created);

        return new AuthResponseDto(
            token.Token,
            created.Username,
            created.Email,
            created.Role,
            token.ExpiresAt);
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default)
    {
        var user = await userRepository.GetByUsernameAsync(dto.Username, cancellationToken);
        if (user is null || !passwordHasher.Verify(dto.Password, user.PasswordHash))
            return null;

        var token = tokenService.GenerateToken(user);
        return new AuthResponseDto(
            token.Token,
            user.Username,
            user.Email,
            user.Role,
            token.ExpiresAt);
    }
}
