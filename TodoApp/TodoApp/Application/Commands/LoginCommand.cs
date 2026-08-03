using Microsoft.AspNetCore.Identity;

namespace TodoApp.Application.Commands
{
    public class LoginCommand
    {
        public string Email { get; }
        public string PasswordHash { get; }
        public LoginCommand(string email, string password)
        {
            Email = email;
            PasswordHash = password;
        }
    }
}
