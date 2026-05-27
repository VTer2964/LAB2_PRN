namespace Lab2Prn.Models.Responses;

public sealed class CourseResponse
{
    public int CourseId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int Credits { get; set; }
}
