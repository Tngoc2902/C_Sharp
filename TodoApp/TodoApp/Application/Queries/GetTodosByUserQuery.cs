using MediatR;
using TodoApp.Application.DTOs;

namespace TodoApp.Application.Queries
{
    public record GetTodosByUserQuery(Guid UserId) : IRequest<List<TodoItemDto>>;
}
