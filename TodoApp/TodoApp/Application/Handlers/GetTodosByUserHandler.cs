using MediatR;
using TodoApp.Application.DTOs;
using TodoApp.Application.Queries;
using TodoApp.Domain.Interfaces;

namespace TodoApp.Application.Handlers
{
    public class GetTodosByUserHandler(ITodoRepository todoRepository)
        : IRequestHandler<GetTodosByUserQuery, List<TodoItemDto>>
    {
        public async Task<List<TodoItemDto>> Handle(GetTodosByUserQuery request, CancellationToken cancellationToken)
        { 
            var todos = await todoRepository.GetByUserAsync(request.UserId);
            return todos.Select(todo => new TodoItemDto
            {
                Id = todo.Id,
                Title = todo.Title,
                Priority = todo.Priority,
                Deadline = todo.Deadline,
                IsCompleted = todo.IsCompleted,
                OrderIndex = todo.OrderIndex
            }).ToList();
        }
    }
}
