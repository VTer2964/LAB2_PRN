using Lab2Prn.Models.Entities;
using Lab2Prn.Models.Requests;
using Lab2Prn.Repositories.Data;
using Lab2Prn.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lab2Prn.Repositories.Implementations;

public sealed class StudentRepository(LmsDbContext dbContext) : IStudentRepository
{
    public async Task<(IReadOnlyList<Student> Items, int Total)> GetAsync(StudentQueryRequest request, CancellationToken cancellationToken)
    {
        var query = dbContext.Students.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var keyword = request.Search.Trim();
            query = query.Where(x => x.FullName.Contains(keyword) || x.Email.Contains(keyword) || x.StudentCode.Contains(keyword));
        }

        query = (request.SortBy?.ToLowerInvariant(), request.Desc) switch
        {
            ("fullname", true) => query.OrderByDescending(x => x.FullName),
            ("fullname", false) => query.OrderBy(x => x.FullName),
            ("age", true) => query.OrderByDescending(x => x.Age),
            ("age", false) => query.OrderBy(x => x.Age),
            ("studentcode", true) => query.OrderByDescending(x => x.StudentCode),
            ("studentcode", false) => query.OrderBy(x => x.StudentCode),
            (_, true) => query.OrderByDescending(x => x.StudentId),
            _ => query.OrderBy(x => x.StudentId)
        };

        if (request.Expand?.Contains("courses", StringComparison.OrdinalIgnoreCase) == true)
        {
            query = query.Include(x => x.Enrollments).ThenInclude(x => x.Course);
        }

        var total = await query.CountAsync(cancellationToken);
        var pageNumber = Math.Max(request.PageNumber, 1);
        var pageSize = Math.Clamp(request.PageSize, 1, 50);
        var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return (items, total);
    }

    public Task<Student?> GetByIdAsync(int id, bool includeCourses, CancellationToken cancellationToken)
    {
        IQueryable<Student> query = dbContext.Students;
        if (includeCourses)
        {
            query = query.Include(x => x.Enrollments).ThenInclude(x => x.Course);
        }

        return query.FirstOrDefaultAsync(x => x.StudentId == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Student>> GetByCourseIdAsync(int courseId, CancellationToken cancellationToken) =>
        await dbContext.Enrollments
            .AsNoTracking()
            .Include(x => x.Student)
            .Where(x => x.CourseId == courseId && x.Student != null)
            .Select(x => x.Student!)
            .ToListAsync(cancellationToken);

    public Task<bool> ExistsByCodeOrEmailAsync(string code, string email, int? exceptStudentId, CancellationToken cancellationToken) =>
        dbContext.Students.AnyAsync(x =>
            (x.StudentCode == code || x.Email == email) &&
            (!exceptStudentId.HasValue || x.StudentId != exceptStudentId.Value), cancellationToken);

    public async Task<Student> AddAsync(Student student, CancellationToken cancellationToken)
    {
        await dbContext.Students.AddAsync(student, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        return student;
    }

    public Task UpdateAsync(Student student, CancellationToken cancellationToken)
    {
        dbContext.Students.Update(student);
        return dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task DeleteAsync(Student student, CancellationToken cancellationToken)
    {
        dbContext.Students.Remove(student);
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
