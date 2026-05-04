using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SchoolManagement.Application.Mapping;
using SchoolManagement.Application.Validators;

namespace SchoolManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(ApplicationMappingProfile));
        services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
        return services;
    }
}
