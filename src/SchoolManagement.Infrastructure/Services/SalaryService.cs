using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Application.Abstractions;
using SchoolManagement.Application.DTOs.Salaries;
using SchoolManagement.Application.Exceptions;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Infrastructure.Persistence;

namespace SchoolManagement.Infrastructure.Services;

public class SalaryService : ISalaryService
{
    private readonly ApplicationDbContext _db;
    private readonly IMapper _mapper;

    public SalaryService(ApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<SalaryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _db.Salaries.AsNoTracking().OrderByDescending(s => s.PaidOnUtc).ToListAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<SalaryDto>>(items);
    }

    public async Task<IReadOnlyList<SalaryDto>> GetByTeacherAsync(int teacherId, CancellationToken cancellationToken = default)
    {
        var exists = await _db.Teachers.AnyAsync(t => t.Id == teacherId, cancellationToken);
        if (!exists)
            throw new NotFoundException($"Teacher {teacherId} was not found.");

        var items = await _db.Salaries.AsNoTracking()
            .Where(s => s.TeacherId == teacherId)
            .OrderByDescending(s => s.PaidOnUtc)
            .ToListAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<SalaryDto>>(items);
    }

    public async Task<SalaryDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Salaries.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id, cancellationToken)
            ?? throw new NotFoundException($"Salary {id} was not found.");
        return _mapper.Map<SalaryDto>(entity);
    }

    public async Task<SalaryDto> CreateAsync(CreateSalaryRequest request, CancellationToken cancellationToken = default)
    {
        var teacherExists = await _db.Teachers.AnyAsync(t => t.Id == request.TeacherId, cancellationToken);
        if (!teacherExists)
            throw new NotFoundException($"Teacher {request.TeacherId} was not found.");

        var duplicate = await _db.Salaries.AnyAsync(
            s => s.TeacherId == request.TeacherId && s.PeriodYear == request.PeriodYear && s.PeriodMonth == request.PeriodMonth,
            cancellationToken);
        if (duplicate)
            throw new BadRequestException("A salary record for this teacher and period already exists.");

        var entity = _mapper.Map<Salary>(request);
        entity.CreatedAtUtc = DateTime.UtcNow;
        _db.Salaries.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return _mapper.Map<SalaryDto>(entity);
    }

    public async Task<SalaryDto> UpdateAsync(int id, UpdateSalaryRequest request, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Salaries.FirstOrDefaultAsync(s => s.Id == id, cancellationToken)
            ?? throw new NotFoundException($"Salary {id} was not found.");

        var duplicate = await _db.Salaries.AnyAsync(
            s => s.TeacherId == entity.TeacherId && s.Id != id && s.PeriodYear == request.PeriodYear && s.PeriodMonth == request.PeriodMonth,
            cancellationToken);
        if (duplicate)
            throw new BadRequestException("Another salary record exists for this teacher and period.");

        _mapper.Map(request, entity);
        await _db.SaveChangesAsync(cancellationToken);
        return _mapper.Map<SalaryDto>(entity);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Salaries.FirstOrDefaultAsync(s => s.Id == id, cancellationToken)
            ?? throw new NotFoundException($"Salary {id} was not found.");
        _db.Salaries.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
