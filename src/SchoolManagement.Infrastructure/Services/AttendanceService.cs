using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Application.Abstractions;
using SchoolManagement.Application.DTOs.Attendance;
using SchoolManagement.Application.Exceptions;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Infrastructure.Persistence;

namespace SchoolManagement.Infrastructure.Services;

public class AttendanceService : IAttendanceService
{
    private readonly ApplicationDbContext _db;
    private readonly IMapper _mapper;

    public AttendanceService(ApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<AttendanceDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _db.Attendances.AsNoTracking().OrderByDescending(a => a.DateUtc).ToListAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<AttendanceDto>>(items);
    }

    public async Task<IReadOnlyList<AttendanceDto>> GetByStudentAsync(int studentId, CancellationToken cancellationToken = default)
    {
        var exists = await _db.Students.AnyAsync(s => s.Id == studentId, cancellationToken);
        if (!exists)
            throw new NotFoundException($"Student {studentId} was not found.");

        var items = await _db.Attendances.AsNoTracking()
            .Where(a => a.StudentId == studentId)
            .OrderByDescending(a => a.DateUtc)
            .ToListAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<AttendanceDto>>(items);
    }

    public async Task<AttendanceDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Attendances.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id, cancellationToken)
            ?? throw new NotFoundException($"Attendance {id} was not found.");
        return _mapper.Map<AttendanceDto>(entity);
    }

    public async Task<AttendanceDto> CreateAsync(CreateAttendanceRequest request, CancellationToken cancellationToken = default)
    {
        var studentExists = await _db.Students.AnyAsync(s => s.Id == request.StudentId, cancellationToken);
        if (!studentExists)
            throw new NotFoundException($"Student {request.StudentId} was not found.");

        var duplicate = await _db.Attendances.AnyAsync(
            a => a.StudentId == request.StudentId && a.DateUtc.Date == request.DateUtc.Date,
            cancellationToken);
        if (duplicate)
            throw new BadRequestException("Attendance for this student on the same day already exists.");

        var entity = _mapper.Map<Attendance>(request);
        entity.DateUtc = request.DateUtc.Date;
        entity.CreatedAtUtc = DateTime.UtcNow;
        _db.Attendances.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return _mapper.Map<AttendanceDto>(entity);
    }

    public async Task<AttendanceDto> UpdateAsync(int id, UpdateAttendanceRequest request, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Attendances.FirstOrDefaultAsync(a => a.Id == id, cancellationToken)
            ?? throw new NotFoundException($"Attendance {id} was not found.");

        var newDate = request.DateUtc.Date;
        var duplicate = await _db.Attendances.AnyAsync(
            a => a.StudentId == entity.StudentId && a.Id != id && a.DateUtc.Date == newDate,
            cancellationToken);
        if (duplicate)
            throw new BadRequestException("Another attendance record exists for this student on the same day.");

        _mapper.Map(request, entity);
        entity.DateUtc = newDate;
        await _db.SaveChangesAsync(cancellationToken);
        return _mapper.Map<AttendanceDto>(entity);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Attendances.FirstOrDefaultAsync(a => a.Id == id, cancellationToken)
            ?? throw new NotFoundException($"Attendance {id} was not found.");
        _db.Attendances.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
