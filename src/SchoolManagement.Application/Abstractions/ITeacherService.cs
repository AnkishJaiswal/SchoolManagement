using SchoolManagement.Application.DTOs.Teachers;

namespace SchoolManagement.Application.Abstractions;

public interface ITeacherService
{
    Task<IReadOnlyList<TeacherDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TeacherDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TeacherDto> CreateAsync(CreateTeacherRequest request, CancellationToken cancellationToken = default);
    Task<TeacherDto> UpdateAsync(int id, UpdateTeacherRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
