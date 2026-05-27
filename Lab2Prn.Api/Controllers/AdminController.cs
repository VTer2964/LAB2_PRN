using Asp.Versioning;
using Lab2Prn.Models.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lab2Prn.Api.Controllers;

[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/admin")]
[Authorize(Roles = "Admin")]
public sealed class AdminController : ControllerBase
{
    [HttpGet("health")]
    public IActionResult Health() =>
        Ok(ApiResponse<object>.Ok(new { Status = "Admin endpoint is protected" }));
}
