namespace Lab2Prn.Models.Requests;

public sealed class StudentQueryRequest
{
    public string? Search { get; set; }
    public string? SortBy { get; set; } = "studentId";
    public bool Desc { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Fields { get; set; }
    public string? Expand { get; set; }
}
