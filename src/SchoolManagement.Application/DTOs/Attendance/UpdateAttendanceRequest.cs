using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Application.DTOs.Attendance;

public class UpdateAttendanceRequest
{
    public DateTime DateUtc { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Notes { get; set; }
}
