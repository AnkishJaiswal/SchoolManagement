using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Application.DTOs.Attendance;

public class CreateAttendanceRequest
{
    public int StudentId { get; set; }
    public DateTime DateUtc { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Notes { get; set; }
}
