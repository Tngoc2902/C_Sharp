namespace TodoApp.Application.Commands
{
    public class RegisterCommand
    {
        public string Email { get; }
        public string PasswordHash { get; }
        public RegisterCommand(string email, string password)
        {
            Email = email;
            PasswordHash = password;
        }
    }
}
