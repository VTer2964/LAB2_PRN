using Lab2Prn.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Lab2Prn.Repositories.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(LmsDbContext dbContext)
    {
        await dbContext.Database.EnsureCreatedAsync();

        if (!await dbContext.Courses.AnyAsync())
        {
            dbContext.Courses.AddRange(
                new Course { Code = "PRN232", Title = "Advanced REST API & Security", Credits = 3 },
                new Course { Code = "SWP391", Title = "Software Development Project", Credits = 4 });
        }

        if (!await dbContext.Students.AnyAsync())
        {
            dbContext.Students.AddRange(
                new Student { StudentCode = "SE19886", FullName = "Nguyen Van An", Email = "an@example.com", Phone = "0901234567", Age = 20, CreatedAt = DateTime.UtcNow },
                new Student { StudentCode = "CE18793", FullName = "Tran Thi Binh", Email = "binh@example.com", Phone = "0912345678", Age = 21, CreatedAt = DateTime.UtcNow });
        }

        if (!await dbContext.Users.AnyAsync())
        {
            var hasher = new PasswordHasher<User>();
            var admin = new User { Username = "admin", Role = "Admin" };
            admin.PasswordHash = hasher.HashPassword(admin, "123456");
            var learner = new User { Username = "student", Role = "Student" };
            learner.PasswordHash = hasher.HashPassword(learner, "123456");
            dbContext.Users.AddRange(admin, learner);
        }

        await dbContext.SaveChangesAsync();

        if (!await dbContext.Enrollments.AnyAsync())
        {
            var student = await dbContext.Students.FirstAsync();
            var course = await dbContext.Courses.FirstAsync();
            dbContext.Enrollments.Add(new Enrollment { StudentId = student.StudentId, CourseId = course.CourseId, EnrolledAt = DateTime.UtcNow });
            await dbContext.SaveChangesAsync();
        }
    }
}
