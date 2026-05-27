using FluentValidation;
using Lab2Prn.Models.Requests;

namespace Lab2Prn.Services.Validators;

public sealed class CreateStudentRequestValidator : AbstractValidator<CreateStudentRequest>
{
    public CreateStudentRequestValidator()
    {
        RuleFor(x => x.StudentCode)
            .Must(x => x.StartsWith("SE") || x.StartsWith("CE"))
            .WithMessage("Only SE and CE student codes are accepted by the custom FluentValidation rule.");

        RuleFor(x => x.Email)
            .Must(x => x.EndsWith("@fpt.edu.vn", StringComparison.OrdinalIgnoreCase) || x.EndsWith("@example.com", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Email must be a school email or example.com demo email.");
    }
}
