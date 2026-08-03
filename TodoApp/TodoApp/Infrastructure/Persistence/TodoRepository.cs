using System.Reflection.Metadata.Ecma335;
using Microsoft.EntityFrameworkCore;
using TodoApp.Domain.Entities;
using TodoApp.Domain.Interfaces;

namespace TodoApp.Infrastructure.Persistence
{
    public class TodoRepository(AppDbContext context) : ITodoRepository
    {
        public async Task<TodoItems?> GetByIdAsync(Guid id) { return await context.TodoItems.FindAsync(id); }

        public async Task<List<TodoItems>> GetByUserAsync(Guid userId)
        {
            return await context.TodoItems
                .Where(todo => todo.UserId == userId)
                .OrderBy(x => x.OrderIndex)
                .ToListAsync();
        }

        public async Task AddAsync(TodoItems todo)
        {
            await context.TodoItems.AddAsync(todo);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TodoItems todo)
        {
            context.TodoItems.Update(todo);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var todo = await context.TodoItems.FindAsync(id);
            if (todo != null)
            {
                context.TodoItems.Remove(todo);
                await context.SaveChangesAsync();
            }
        }
    }
}
