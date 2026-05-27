using FluentValidation;
using Lab2Prn.Models.Common;
using Lab2Prn.Models.Entities;
using Lab2Prn.Models.Requests;
using Lab2Prn.Models.Responses;
using Lab2Prn.Repositories.Interfaces;
using Lab2Prn.Services.Interfaces;

namespace Lab2Prn.Services.Implementations;

public sealed class StudentService(
    IStudentRepository studentRepository,
    IValidator<CreateStudentRequest> createStudentValidator) : IStudentService
{
    public async Task<PagedResult<StudentResponse>> GetAsync(StudentQueryRequest request, CancellationToken cancellationToken)
    {
        NormalizePaging(request);
        var (items, total) = await studentRepository.GetAsync(request, cancellationToken);
        var mapped = items.Select(x => ApplyFieldSelection(Map(x, request.Expand?.Contains("courses", StringComparison.OrdinalIgnoreCase) == true), request.Fields)).ToList();

        return new PagedResult<StudentResponse>
        {
            Items = mapped,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize,
            TotalItems = total
        };
    }

    public async Task<StudentResponse?> GetByIdAsync(int id, bool includeCourses, CancellationToken cancellationToken)
    {
        var student = await studentRepository.GetByIdAsync(id, includeCourses, cancellationToken);
        return student is null ? null : Map(student, includeCourses);
    }

    public async Task<IReadOnlyList<StudentResponse>> GetByCourseIdAsync(int courseId, CancellationToken cancellationToken)
    {
        var students = await studentRepository.GetByCourseIdAsync(courseId, cancellationToken);
        return students.Select(x => Map(x, false)).ToList();
    }

    public async Task<(StudentResponse? Student, IReadOnlyDictionary<string, string[]>? Errors)> CreateAsync(CreateStudentRequest request, CancellationToken cancellationToken)
    {
        var validation = await createStudentValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return (null, validation.Errors.GroupBy(x => x.PropertyName).ToDictionary(x => x.Key, x => x.Select(e => e.ErrorMessage).ToArray()));
        }

        if (await studentRepository.ExistsByCodeOrEmailAsync(request.StudentCode, request.Email, null, cancellationToken))
        {
            return (null, new Dictionary<string, string[]> { ["Student"] = ["Student code or email already exists."] });
        }

        var student = new Student
        {
            StudentCode = request.StudentCode,
            FullName = request.FullName,
            Email = request.Email,
            Phone = request.Phone,
            Age = request.Age,
            CreatedAt = DateTime.UtcNow
        };

        await studentRepository.AddAsync(student, cancellationToken);
        return (Map(student, false), null);
    }

    public async Task<StudentResponse?> UpdateAsync(int id, UpdateStudentRequest request, CancellationToken cancellationToken)
    {
        var student = await studentRepository.GetByIdAsync(id, false, cancellationToken);
        if (student is null)
        {
            return null;
        }

        student.FullName = request.FullName;
        student.Email = request.Email;
        student.Phone = request.Phone;
        student.Age = request.Age;
        await studentRepository.UpdateAsync(student, cancellationToken);
        return Map(student, false);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var student = await studentRepository.GetByIdAsync(id, false, cancellationToken);
        if (student is null)
        {
            return false;
        }

        await studentRepository.DeleteAsync(student, cancellationToken);
        return true;
    }

    private static void NormalizePaging(StudentQueryRequest request)
    {
        request.PageNumber = Math.Max(request.PageNumber, 1);
        request.PageSize = Math.Clamp(request.PageSize, 1, 50);
    }

    private static StudentResponse Map(Student student, bool includeCourses) => new()
    {
        StudentId = student.StudentId,
        StudentCode = student.StudentCode,
        FullName = student.FullName,
        Email = student.Email,
        Phone = student.Phone,
        Age = student.Age,
        Courses = includeCourses
            ? student.Enrollments.Where(x => x.Course is not null).Select(x => new CourseResponse
            {
                CourseId = x.Course!.CourseId,
                Code = x.Course.Code,
                Title = x.Course.Title,
                Credits = x.Course.Credits
            }).ToList()
            : null
    };

    private static StudentResponse ApplyFieldSelection(StudentResponse student, string? fields)
    {
        if (string.IsNullOrWhiteSpace(fields))
        {
            return student;
        }

        var requested = fields.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        return new StudentResponse
        {
            StudentId = requested.Contains(nameof(student.StudentId)) ? student.StudentId : null,
            StudentCode = requested.Contains(nameof(student.StudentCode)) ? student.StudentCode : null,
            FullName = requested.Contains(nameof(student.FullName)) ? student.FullName : null,
            Email = requested.Contains(nameof(student.Email)) ? student.Email : null,
            Phone = requested.Contains(nameof(student.Phone)) ? student.Phone : null,
            Age = requested.Contains(nameof(student.Age)) ? student.Age : null,
            Courses = requested.Contains(nameof(student.Courses)) ? student.Courses : null
        };
    }
}
