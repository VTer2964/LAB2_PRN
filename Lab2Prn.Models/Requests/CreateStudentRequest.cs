using System.ComponentModel.DataAnnotations;

namespace Lab2Prn.Models.Requests;

public sealed class CreateStudentRequest
{
    [Required]
    [RegularExpression("^(SE|CE|HE)\\d{5}$", ErrorMessage = "StudentCode must follow FPTU style, for example SE19886 or CE18793.")]
    public string StudentCode { get; set; } = string.Empty;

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
