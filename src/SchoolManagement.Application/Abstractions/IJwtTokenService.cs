namespace SchoolManagement.Application.Abstractions;

public interface IJwtTokenService
{
    string CreateToken(string userId, string email, IEnumerable<string> roles, out DateTime expiresAtUtc);
}
