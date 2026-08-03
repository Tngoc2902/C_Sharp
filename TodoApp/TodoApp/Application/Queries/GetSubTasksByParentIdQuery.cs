using MediatR;
using TodoApp.Application.DTOs;

namespace TodoApp.Application.Queries
{
    public record GetSubTasksByParentIdQuery(Guid ParentId) : IRequest<List<TodoItemDto>>;
}
