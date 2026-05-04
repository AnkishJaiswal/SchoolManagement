using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Application.Abstractions;
using SchoolManagement.Application.DTOs.Students;
using SchoolManagement.Application.Exceptions;
using SchoolManagement.Domain.Entities;
using SchoolManagement.Infrastructure.Persistence;

namespace SchoolManagement.Infrastructure.Services;

public class StudentService : IStudentService
{
    private readonly ApplicationDbContext _db;
    private readonly IMapper _mapper;

    public StudentService(ApplicationDbContext db, IMapper mapper)
    {
        _db = db;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<StudentDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var items = await _db.Students.AsNoTracking().OrderBy(s => s.LastName).ThenBy(s => s.FirstName).ToListAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<StudentDto>>(items);
    }

    public async Task<StudentDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Students.AsNoTracking().FirstOrDefaultAsync(s => s.Id == id, cancellationToken)
            ?? throw new NotFoundException($"Student {id} was not found.");
        return _mapper.Map<StudentDto>(entity);
    }

    public async Task<StudentDto> CreateAsync(CreateStudentRequest request, CancellationToken cancellationToken = default)
    {
        var emailTaken = await _db.Students.AnyAsync(s => s.Email == request.Email, cancellationToken);
        if (emailTaken)
            throw new BadRequestException("A student with this email already exists.");

        var entity = _mapper.Map<Student>(request);
        entity.CreatedAtUtc = DateTime.UtcNow;
        _db.Students.Add(entity);
        await _db.SaveChangesAsync(cancellationToken);
        return _mapper.Map<StudentDto>(entity);
    }

    public async Task<StudentDto> UpdateAsync(int id, UpdateStudentRequest request, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Students.FirstOrDefaultAsync(s => s.Id == id, cancellationToken)
            ?? throw new NotFoundException($"Student {id} was not found.");

        var emailTaken = await _db.Students.AnyAsync(s => s.Email == request.Email && s.Id != id, cancellationToken);
        if (emailTaken)
            throw new BadRequestException("Another student is already using this email.");

        _mapper.Map(request, entity);
        await _db.SaveChangesAsync(cancellationToken);
        return _mapper.Map<StudentDto>(entity);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await _db.Students.FirstOrDefaultAsync(s => s.Id == id, cancellationToken)
            ?? throw new NotFoundException($"Student {id} was not found.");
        _db.Students.Remove(entity);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
