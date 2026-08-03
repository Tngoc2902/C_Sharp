using TodoApp.Domain.Entities;

namespace TodoApp.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task AddAsync(User user);
        Task<List<User>> GetByAsync();
    }
}
