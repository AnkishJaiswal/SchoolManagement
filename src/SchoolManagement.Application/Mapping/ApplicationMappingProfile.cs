using AutoMapper;
using SchoolManagement.Application.DTOs.Attendance;
using SchoolManagement.Application.DTOs.Salaries;
using SchoolManagement.Application.DTOs.Students;
using SchoolManagement.Application.DTOs.Teachers;
using SchoolManagement.Domain.Entities;

namespace SchoolManagement.Application.Mapping;

public class ApplicationMappingProfile : Profile
{
    public ApplicationMappingProfile()
    {
        CreateMap<Student, StudentDto>();
        CreateMap<CreateStudentRequest, Student>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAtUtc, o => o.Ignore())
            .ForMember(d => d.Attendances, o => o.Ignore());
        CreateMap<UpdateStudentRequest, Student>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAtUtc, o => o.Ignore())
            .ForMember(d => d.Attendances, o => o.Ignore());

        CreateMap<Teacher, TeacherDto>();
        CreateMap<CreateTeacherRequest, Teacher>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAtUtc, o => o.Ignore())
            .ForMember(d => d.Salaries, o => o.Ignore());
        CreateMap<UpdateTeacherRequest, Teacher>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAtUtc, o => o.Ignore())
            .ForMember(d => d.Salaries, o => o.Ignore());

        CreateMap<Attendance, AttendanceDto>();
        CreateMap<CreateAttendanceRequest, Attendance>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAtUtc, o => o.Ignore())
            .ForMember(d => d.Student, o => o.Ignore());
        CreateMap<UpdateAttendanceRequest, Attendance>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.StudentId, o => o.Ignore())
            .ForMember(d => d.CreatedAtUtc, o => o.Ignore())
            .ForMember(d => d.Student, o => o.Ignore());

        CreateMap<Salary, SalaryDto>();
        CreateMap<CreateSalaryRequest, Salary>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.CreatedAtUtc, o => o.Ignore())
            .ForMember(d => d.Teacher, o => o.Ignore());
        CreateMap<UpdateSalaryRequest, Salary>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.TeacherId, o => o.Ignore())
            .ForMember(d => d.CreatedAtUtc, o => o.Ignore())
            .ForMember(d => d.Teacher, o => o.Ignore());
    }
}
