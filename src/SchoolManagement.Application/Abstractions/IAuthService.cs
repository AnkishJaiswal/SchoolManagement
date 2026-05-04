using SchoolManagement.Application.DTOs.Auth;

namespace SchoolManagement.Application.Abstractions;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task RegisterAsync(RegisterRequest request, bool callerIsAdmin, CancellationToken cancellationToken = default);
}
