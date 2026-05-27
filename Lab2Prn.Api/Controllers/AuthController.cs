using Lab2Prn.Models.Common;
using Lab2Prn.Models.Requests;
using Lab2Prn.Models.Responses;
using Lab2Prn.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Lab2Prn.Api.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var response = await authService.LoginAsync(request, cancellationToken);
        return response is null
            ? Unauthorized(ApiResponse<object>.Fail("Invalid username or password"))
            : Ok(ApiResponse<LoginResponse>.Ok(response, "Login successfully"));
    }

    [HttpPost("refresh-token")]
    [ProducesResponseType(typeof(ApiResponse<LoginResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        var response = await authService.RefreshTokenAsync(request, cancellationToken);
        return response is null
            ? Unauthorized(ApiResponse<object>.Fail("Invalid refresh token"))
            : Ok(ApiResponse<LoginResponse>.Ok(response, "Token refreshed successfully"));
    }
}
