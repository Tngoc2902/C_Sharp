using MediatR;
using TodoApp.Application.DTOs;

namespace TodoApp.Application.Commands
{
    public record DeleteTodoCommand(Guid TodoId) : IRequest<Unit>;
}
