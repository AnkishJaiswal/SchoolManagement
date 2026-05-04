using FluentValidation;
using SchoolManagement.Application.DTOs.Attendance;

namespace SchoolManagement.Application.Validators;

public class UpdateAttendanceRequestValidator : AbstractValidator<UpdateAttendanceRequest>
{
    public UpdateAttendanceRequestValidator()
    {
        RuleFor(x => x.DateUtc).NotEmpty();
        RuleFor(x => x.Notes).MaximumLength(500);
    }
}
