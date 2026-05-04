using SchoolManagement.Domain.Enums;

namespace SchoolManagement.Application.DTOs.Attendance;

public class AttendanceDto
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public DateTime DateUtc { get; set; }
    public AttendanceStatus Status { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}
