namespace Lab2Prn.Models.Responses;

public sealed class StudentResponse
{
    public int? StudentId { get; set; }
    public string? StudentCode { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public int? Age { get; set; }
    public List<CourseResponse>? Courses { get; set; }
}
