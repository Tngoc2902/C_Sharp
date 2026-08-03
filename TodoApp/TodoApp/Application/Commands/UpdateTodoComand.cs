using System.Reflection.Metadata;
using MediatR;
using TodoApp.Domain.Enums;
namespace TodoApp.Application.Commands
{
    public record UpdateTodoComand(
        Guid TodoId,
        string Title,
        PriorityLevel Priority,
        DateTime? Deadline
    ) : IRequest<Unit>;
}
