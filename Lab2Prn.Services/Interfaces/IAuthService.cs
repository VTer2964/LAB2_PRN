using Lab2Prn.Models.Requests;
using Lab2Prn.Models.Responses;

namespace Lab2Prn.Services.Interfaces;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
    Task<LoginResponse?> RefreshTokenAsync(RefreshTokenRequest request, CancellationToken cancellationToken);
}
