using System.ComponentModel.DataAnnotations;

namespace Lab2Prn.Models.Requests;

public sealed class UpdateStudentRequest
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Phone]
    public string Phone { get; set; } = string.Empty;

    [Range(16, 80)]
    public int Age { get; set; }
}
