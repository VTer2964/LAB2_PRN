using Lab2Prn.Models.Entities;
using Lab2Prn.Repositories.Data;
using Lab2Prn.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lab2Prn.Repositories.Implementations;

public sealed class AuthRepository(LmsDbContext dbContext) : IAuthRepository
{
    public Task<User?> GetUserByUsernameAsync(string username, CancellationToken cancellationToken) =>
        dbContext.Users.FirstOrDefaultAsync(x => x.Username == username, cancellationToken);

    public Task<User?> GetUserByRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken) =>
        dbContext.Users
            .Include(x => x.RefreshTokens)
            .FirstOrDefaultAsync(x => x.RefreshTokens.Any(t => t.Token == refreshToken), cancellationToken);

    public async Task AddRefreshTokenAsync(RefreshToken refreshToken, CancellationToken cancellationToken)
    {
        await dbContext.RefreshTokens.AddAsync(refreshToken, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
