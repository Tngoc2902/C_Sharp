using TodoApp.Domain.Entities;
using TodoApp.Domain.Enums;

namespace TodoApp.Domain.Interfaces
{
    public interface ITodoRepository
    {
        Task<TodoItems?> GetByIdAsync(Guid id);
        Task<List<TodoItems>> GetByUserAsync(Guid userId);
        Task AddAsync(TodoItems todo);
        Task UpdateAsync(TodoItems todo);
        Task DeleteAsync(Guid id);
    }
}



