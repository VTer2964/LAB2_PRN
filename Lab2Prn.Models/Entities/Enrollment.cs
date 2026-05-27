namespace Lab2Prn.Models.Entities;

public sealed class Enrollment
{
    public int EnrollmentId { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public DateTime EnrolledAt { get; set; }
    public Student? Student { get; set; }
    public Course? Course { get; set; }
}
