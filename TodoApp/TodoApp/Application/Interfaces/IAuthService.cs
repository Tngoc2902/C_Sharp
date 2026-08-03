using TodoApp.Domain.Entities;

namespace TodoApp.Infrastructure.Auth;

public interface IAuthService
{
    string HashPassword(string password);
    bool VerifyPassword(string password, string hashed);
    string GenerateJwtToken(User user);
}