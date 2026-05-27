namespace Lab2Prn.Models.Entities;

public sealed class Course
{
    public int CourseId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int Credits { get; set; }
    public ICollection<Enrollment> Enrollments { get; set; } = [];
}
