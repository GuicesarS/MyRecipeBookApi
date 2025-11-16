using MyRecipeBook.Domain.Entities;

namespace MyRecipeBook.Domain.Repositories.Token;

public interface ITokenRepository
{
    Task<Entities.RefreshTokens?> Get(string refreshToken);
    Task SaveNewRefreshToken(Entities.RefreshTokens refreshToken);
}
