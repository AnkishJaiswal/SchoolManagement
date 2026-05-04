using System.Net;
using System.Text.Json;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using SchoolManagement.Application.Exceptions;

namespace SchoolManagement.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);
            await HandleAsync(context, ex);
        }
    }

    private static Task HandleAsync(HttpContext context, Exception exception)
    {
        var (status, title, detail, errors) = MapException(exception);

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)status;

        var problem = new
        {
            type = $"https://httpstatuses.io/{(int)status}",
            title,
            status = (int)status,
            detail,
            errors,
            traceId = context.TraceIdentifier
        };

        return context.Response.WriteAsync(JsonSerializer.Serialize(problem, JsonOptions));
    }

    private static (HttpStatusCode status, string title, string? detail, IDictionary<string, string[]>? errors) MapException(
        Exception exception)
    {
        return exception switch
        {
            ValidationException vex => (
                HttpStatusCode.BadRequest,
                "Validation failed",
                "One or more validation errors occurred.",
                vex.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())),

            BadRequestException bex => (HttpStatusCode.BadRequest, "Bad request", bex.Message, null),
            NotFoundException nfex => (HttpStatusCode.NotFound, "Not found", nfex.Message, null),
            UnauthorizedAppException uaex => (HttpStatusCode.Unauthorized, "Unauthorized", uaex.Message, null),

            InvalidOperationException ioex when ioex.Message.StartsWith("Jwt:Key", StringComparison.Ordinal) => (
                HttpStatusCode.InternalServerError,
                "Configuration error",
                ioex.Message,
                null),

            DbUpdateException dbex => (
                HttpStatusCode.Conflict,
                "Database conflict",
                dbex.InnerException?.Message ?? dbex.Message,
                null),

            _ => (
                HttpStatusCode.InternalServerError,
                "Server error",
                "An unexpected error occurred.",
                null)
        };
    }
}
