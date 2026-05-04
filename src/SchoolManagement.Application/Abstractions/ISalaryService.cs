using SchoolManagement.Application.DTOs.Salaries;

namespace SchoolManagement.Application.Abstractions;

public interface ISalaryService
{
    Task<IReadOnlyList<SalaryDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SalaryDto>> GetByTeacherAsync(int teacherId, CancellationToken cancellationToken = default);
    Task<SalaryDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<SalaryDto> CreateAsync(CreateSalaryRequest request, CancellationToken cancellationToken = default);
    Task<SalaryDto> UpdateAsync(int id, UpdateSalaryRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
