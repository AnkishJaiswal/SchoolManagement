using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Application.Abstractions;
using SchoolManagement.Application.DTOs.Teachers;
using SchoolManagement.Application.Exceptions;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Infrastructure.Persistence;

namespace SchoolManagement.Infrastructure.Services;

public class TeacherService : ITeacherService
{
    private readonly ApplicationDbContext _db;
    private readonly IMapper _mapper;

    public TeacherService(ApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<TeacherDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _db.Teachers.AsNoTracking().OrderBy(t => t.LastName).ThenBy(t => t.FirstName).ToListAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<TeacherDto>>(items);
    }

    public async Task<TeacherDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Teachers.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, cancellationToken)
            ?? throw new NotFoundException($"Teacher {id} was not found.");
        return _mapper.Map<TeacherDto>(entity);
    }

    public async Task<TeacherDto> CreateAsync(CreateTeacherRequest request, CancellationToken cancellationToken = default)
    {
        var emailTaken = await _db.Teachers.AnyAsync(t => t.Email == request.Email, cancellationToken);
        if (emailTaken)
            throw new BadRequestException("A teacher with this email already exists.");

        var entity = _mapper.Map<Teacher>(request);
        entity.CreatedAtUtc = DateTime.UtcNow;
        _db.Teachers.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return _mapper.Map<TeacherDto>(entity);
    }

    public async Task<TeacherDto> UpdateAsync(int id, UpdateTeacherRequest request, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Teachers.FirstOrDefaultAsync(t => t.Id == id, cancellationToken)
            ?? throw new NotFoundException($"Teacher {id} was not found.");

        var emailTaken = await _db.Teachers.AnyAsync(t => t.Email == request.Email && t.Id != id, cancellationToken);
        if (emailTaken)
            throw new BadRequestException("Another teacher is already using this email.");

        _mapper.Map(request, entity);
        await _db.SaveChangesAsync(cancellationToken);
        return _mapper.Map<TeacherDto>(entity);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Teachers.FirstOrDefaultAsync(t => t.Id == id, cancellationToken)
            ?? throw new NotFoundException($"Teacher {id} was not found.");
        _db.Teachers.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
