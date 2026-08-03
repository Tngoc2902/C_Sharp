using MediatR;
using TodoApp.Application.Commands;
using TodoApp.Domain.Interfaces;
using TodoApp.Infrastructure.Persistence;

namespace TodoApp.Application.Handlers
{
    public class DeleteTodoHandler(ITodoRepository todoRepository) : IRequestHandler<DeleteTodoCommand,Unit>
    {
        public async Task<Unit> Handle(DeleteTodoCommand request, CancellationToken cancellationToken)
        {
            var todo = await todoRepository.GetByIdAsync(request.TodoId);
            if (todo == null)
                throw new KeyNotFoundException($"Todo with ID {request.TodoId} not found.");

            await todoRepository.DeleteAsync(todo.Id);

            return Unit.Value;
        }
    }
}
