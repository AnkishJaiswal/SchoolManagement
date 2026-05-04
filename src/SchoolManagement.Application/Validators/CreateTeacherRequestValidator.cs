using FluentValidation;
using SchoolManagement.Application.DTOs.Teachers;

namespace SchoolManagement.Application.Validators;

public class CreateTeacherRequestValidator : AbstractValidator<CreateTeacherRequest>
{
    public CreateTeacherRequestValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Department).NotEmpty().MaximumLength(150);
        RuleFor(x => x.HireDateUtc).LessThanOrEqualTo(_ => DateTime.UtcNow.AddDays(1));
    }
}
