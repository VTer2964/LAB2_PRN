using Lab2Prn.Models.Entities;
using Lab2Prn.Models.Requests;

namespace Lab2Prn.Repositories.Interfaces;

public interface IStudentRepository
{
    Task<(IReadOnlyList<Student> Items, int Total)> GetAsync(StudentQueryRequest request, CancellationToken cancellationToken);
    Task<Student?> GetByIdAsync(int id, bool includeCourses, CancellationToken cancellationToken);
    Task<IReadOnlyList<Student>> GetByCourseIdAsync(int courseId, CancellationToken cancellationToken);
    Task<bool> ExistsByCodeOrEmailAsync(string code, string email, int? exceptStudentId, CancellationToken cancellationToken);
    Task<Student> AddAsync(Student student, CancellationToken cancellationToken);
    Task UpdateAsync(Student student, CancellationToken cancellationToken);
    Task DeleteAsync(Student student, CancellationToken cancellationToken);
}
