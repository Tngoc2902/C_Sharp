using MediatR;
using TodoApp.Application.DTOs;
using TodoApp.Domain.Entities;
using TodoApp.Domain.Interfaces;
using TodoApp.Application.Commands;

namespace TodoApp.Application.Handlers
{
    public class CreateTodoHandler(ITodoRepository todoRepository) : IRequestHandler<CreateTodoCommand, Guid>
    {
        public async Task<Guid> Handle(CreateTodoCommand request, CancellationToken cancellationToken)
        {
            var todo = new TodoItems(
                title: request.Title,
                priority: request.Priority,
                userId: request.UserId,
                deadline: request.Deadline,
                orderIndex: 0 
            );

            await todoRepository.AddAsync(todo);
            return todo.Id;
        }

    }
}
