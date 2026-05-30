using GameStore.Domain.Entities;

namespace GameStore.Application.Interfaces;

public interface ITokenService
{
    AuthTokenResult GenerateToken(User user);
}

public record AuthTokenResult(string Token, DateTime ExpiresAt);
