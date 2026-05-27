using Lab2Prn.Models.Common;
using Lab2Prn.Models.Requests;
using Lab2Prn.Models.Responses;

namespace Lab2Prn.Services.Interfaces;

public interface IStudentService
{
    Task<PagedResult<StudentResponse>> GetAsync(StudentQueryRequest request, CancellationToken cancellationToken);
    Task<StudentResponse?> GetByIdAsync(int id, bool includeCourses, CancellationToken cancellationToken);
    Task<IReadOnlyList<StudentResponse>> GetByCourseIdAsync(int courseId, CancellationToken cancellationToken);
    Task<(StudentResponse? Student, IReadOnlyDictionary<string, string[]>? Errors)> CreateAsync(CreateStudentRequest request, CancellationToken cancellationToken);
    Task<StudentResponse?> UpdateAsync(int id, UpdateStudentRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
