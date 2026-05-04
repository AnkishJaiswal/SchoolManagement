using SchoolManagement.Application.DTOs.Attendance;

namespace SchoolManagement.Application.Abstractions;

public interface IAttendanceService
{
    Task<IReadOnlyList<AttendanceDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AttendanceDto>> GetByStudentAsync(int studentId, CancellationToken cancellationToken = default);
    Task<AttendanceDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<AttendanceDto> CreateAsync(CreateAttendanceRequest request, CancellationToken cancellationToken = default);
    Task<AttendanceDto> UpdateAsync(int id, UpdateAttendanceRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
