using MediatR;
using TodoApp.Domain.Enums;

namespace TodoApp.Application.Commands;

public record CreateSubTaskCommand(
    string Title,
    PriorityLevel Priority,
    Guid UserId,
    DateTime? Deadline,
    Guid? ParentId = null
) : IRequest<Guid>;
