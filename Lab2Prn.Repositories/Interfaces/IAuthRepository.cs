using Lab2Prn.Models.Entities;

namespace Lab2Prn.Repositories.Interfaces;

public interface IAuthRepository
{
    Task<User?> GetUserByUsernameAsync(string username, CancellationToken cancellationToken);
    Task<User?> GetUserByRefreshTokenAsync(string refreshToken, CancellationToken cancellationToken);
    Task AddRefreshTokenAsync(RefreshToken refreshToken, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
