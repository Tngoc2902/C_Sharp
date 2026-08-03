using TodoApp.Application.Interfaces;

namespace TodoApp.Domain.Entities
{
    public class User : IEntityDateTime
    {
        public readonly record struct Id
        {
            public Id(long value)
            {
                Value = value;
            }
            public long Value { get; }
        }
        public Id UserId { get; private set; }
        public string Email { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public bool IsEmailConfirmed { get; private set; } = false;
        public DateTime CreatedTime { get ; set ; }
        public DateTime? UpdatedTime { get ; set; }

        private User() { }
        public User(string email ,string password,bool isConfirmed)
        {
            Email = email;
            PasswordHash = password;
            IsEmailConfirmed = isConfirmed;
        }

        public void UpdatePassword(string newPasswordHash)
        {
            PasswordHash = newPasswordHash;
        }
    }
}