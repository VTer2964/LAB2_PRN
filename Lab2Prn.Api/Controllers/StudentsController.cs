using Asp.Versioning;
using Lab2Prn.Models.Common;
using Lab2Prn.Models.Requests;
using Lab2Prn.Models.Responses;
using Lab2Prn.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lab2Prn.Api.Controllers;

[ApiController]
[ApiVersion(1.0)]
[ApiVersion(2.0)]
[Route("api/v{version:apiVersion}/students")]
public sealed class StudentsController(IStudentService studentService) : ControllerBase
{
    [HttpGet]
    [Authorize]
    [MapToApiVersion(1.0)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<StudentResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStudents(
        [FromQuery] StudentQueryRequest request,
        [FromHeader(Name = "X-Request-Id")] string? requestId,
        CancellationToken cancellationToken)
    {
        Response.Headers["X-Request-Id"] = requestId ?? HttpContext.TraceIdentifier;
        var result = await studentService.GetAsync(request, cancellationToken);
        return Ok(ApiResponse<PagedResult<StudentResponse>>.Ok(result));
    }

    [HttpGet]
    [Authorize]
    [MapToApiVersion(2.0)]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<StudentResponse>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStudentsV2([FromQuery] StudentQueryRequest request, CancellationToken cancellationToken)
    {
        request.Expand ??= "courses";
        var result = await studentService.GetAsync(request, cancellationToken);
        return Ok(ApiResponse<object>.Ok(new { ApiVersion = "v2", Result = result }));
    }

    [HttpGet("{id:int}", Name = "GetStudentById")]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStudent([FromRoute] int id, [FromQuery] bool includeCourses, CancellationToken cancellationToken)
    {
        var student = await studentService.GetByIdAsync(id, includeCourses, cancellationToken);
        return student is null
            ? NotFound(ApiResponse<object>.Fail("Student not found"))
            : Ok(ApiResponse<StudentResponse>.Ok(student));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(ApiResponse<StudentResponse>), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateStudent([FromBody] CreateStudentRequest request, CancellationToken cancellationToken)
    {
        var (student, errors) = await studentService.CreateAsync(request, cancellationToken);
        if (errors is not null)
        {
            return BadRequest(ApiResponse<object>.Fail("Validation failed", errors));
        }

        return CreatedAtRoute("GetStudentById", new { id = student!.StudentId, version = "1" }, ApiResponse<StudentResponse>.Ok(student, "Student created"));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStudent([FromRoute] int id, [FromBody] UpdateStudentRequest request, CancellationToken cancellationToken)
    {
        var student = await studentService.UpdateAsync(id, request, cancellationToken);
        return student is null
            ? NotFound(ApiResponse<object>.Fail("Student not found"))
            : Ok(ApiResponse<StudentResponse>.Ok(student, "Student updated"));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteStudent([FromRoute] int id, CancellationToken cancellationToken)
    {
        var deleted = await studentService.DeleteAsync(id, cancellationToken);
        return deleted
            ? Ok(ApiResponse<object>.Ok(null, "Student deleted"))
            : NotFound(ApiResponse<object>.Fail("Student not found"));
    }
}
