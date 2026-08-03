using MediatR;
using TodoApp.Domain.Enums;

namespace TodoApp.Application.Commands
{
    public record CreateTodoCommand(
        string Title,
        PriorityLevel Priority,
        Guid UserId,
        DateTime? Deadline
    ) : IRequest<Guid>;

}