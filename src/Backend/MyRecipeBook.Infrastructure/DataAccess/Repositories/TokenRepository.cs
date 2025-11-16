using Microsoft.EntityFrameworkCore;
using MyRecipeBook.Domain.Entities;
using MyRecipeBook.Domain.Repositories.Token;

namespace MyRecipeBook.Infrastructure.DataAccess.Repositories;

public class TokenRepository : ITokenRepository
{
    private readonly MyRecipeBookDbContext _dbContext;
    public TokenRepository(MyRecipeBookDbContext dbContext) => _dbContext = dbContext;

    public async Task<RefreshTokens?> Get(string refreshToken)
    {
        return await _dbContext
            .RefreshTokens
            .AsNoTracking()
            .Include(token => token.User)
            .FirstOrDefaultAsync(token => token.Value.Equals(refreshToken));
    }

    public async Task SaveNewRefreshToken(RefreshTokens refreshTokens)
    {
        var tokens = _dbContext.RefreshTokens.Where(token => token.UserId == refreshTokens.UserId);

        _dbContext.RefreshTokens.RemoveRange(tokens);

        await _dbContext.RefreshTokens.AddAsync(refreshTokens);
    }
}
