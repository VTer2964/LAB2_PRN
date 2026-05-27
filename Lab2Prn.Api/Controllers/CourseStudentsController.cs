using Asp.Versioning;
using Lab2Prn.Models.Common;
using Lab2Prn.Models.Responses;
using Lab2Prn.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lab2Prn.Api.Controllers;

[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/courses/{courseId:int}/students")]
public sealed class CourseStudentsController(IStudentService studentService) : ControllerBase
{
    [HttpGet]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<StudentResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStudentsByCourse([FromRoute] int courseId, CancellationToken cancellationToken)
    {
        var students = await studentService.GetByCourseIdAsync(courseId, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<StudentResponse>>.Ok(students));
    }
}
