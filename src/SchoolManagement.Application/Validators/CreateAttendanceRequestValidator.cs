using FluentValidation;
using SchoolManagement.Application.DTOs.Attendance;

namespace SchoolManagement.Application.Validators;

public class CreateAttendanceRequestValidator : AbstractValidator<CreateAttendanceRequest>
{
    public CreateAttendanceRequestValidator()
    {
        RuleFor(x => x.StudentId).GreaterThan(0);
        RuleFor(x => x.DateUtc).NotEmpty();
        RuleFor(x => x.Notes).MaximumLength(500);
    }
}
