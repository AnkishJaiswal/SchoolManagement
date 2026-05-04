using System.Text;

namespace SchoolManagement.Api.Middleware;

public class RequestPayloadLoggingMiddleware
{
    private const int MaxPayloadChars = 1_048_576;
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestPayloadLoggingMiddleware> _logger;

    public RequestPayloadLoggingMiddleware(RequestDelegate next, ILogger<RequestPayloadLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        context.Request.EnableBuffering();

        string? bodyText = null;
        if (context.Request.ContentLength is > 0 || context.Request.Body.CanSeek)
        {
            context.Request.Body.Position = 0;
            using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
            bodyText = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;

            if (bodyText.Length > MaxPayloadChars)
                bodyText = bodyText[..MaxPayloadChars] + "\n... [payload truncated for logging]";
        }

        var authHeader = context.Request.Headers.Authorization.ToString();
        var authSummary = string.IsNullOrEmpty(authHeader) ? "(none)" : "Bearer **[redacted]**";

        _logger.LogInformation(
            "HTTP {Method} {Path}{QueryString} | Authorization: {Authorization} | Payload: {Payload}",
            context.Request.Method,
            context.Request.Path,
            context.Request.QueryString.HasValue ? context.Request.QueryString.Value : string.Empty,
            authSummary,
            bodyText ?? "(empty)");

        await _next(context);
    }
}
