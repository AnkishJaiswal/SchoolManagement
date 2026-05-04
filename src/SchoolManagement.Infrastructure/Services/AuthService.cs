using Microsoft.AspNetCore.Identity;
using SchoolManagement.Application.Abstractions;
using SchoolManagement.Application.Common;
using SchoolManagement.Application.DTOs.Auth;
using SchoolManagement.Application.Exceptions;
using SchoolManagement.Infrastructure.Identity;

namespace SchoolManagement.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(UserManager<ApplicationUser> userManager, IJwtTokenService jwtTokenService)
    {
        _userManager = userManager;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null || !await _userManager.CheckPasswordAsync(user, request.Password))
            throw new UnauthorizedAppException("Invalid email or password.");

        var roles = await _userManager.GetRolesAsync(user);
        var token = _jwtTokenService.CreateToken(user.Id, user.Email ?? request.Email, roles, out var expiresAt);

        return new AuthResponseDto
        {
            Token = token,
            ExpiresAtUtc = expiresAt,
            Email = user.Email ?? request.Email,
            Roles = roles.ToList()
        };
    }

    public async Task RegisterAsync(RegisterRequest request, bool callerIsAdmin, CancellationToken cancellationToken = default)
    {
        var normalizedRole = AppRoles.All.FirstOrDefault(r =>
            string.Equals(r, request.Role, StringComparison.OrdinalIgnoreCase))
            ?? throw new BadRequestException("Invalid role.");

        if (!callerIsAdmin)
        {
            if (!string.Equals(normalizedRole, AppRoles.Student, StringComparison.Ordinal))
                throw new BadRequestException("Public registration is limited to the Student role.");
        }

        var existing = await _userManager.FindByEmailAsync(request.Email);
        if (existing is not null)
            throw new BadRequestException("A user with this email already exists.");

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            var message = string.Join(" ", result.Errors.Select(e => e.Description));
            throw new BadRequestException(message);
        }

        await _userManager.AddToRoleAsync(user, normalizedRole);
    }
}
