using MediatR;
using TodoApp.Application.Commands;
using TodoApp.Domain.Interfaces;

namespace TodoApp.Application.Handlers
{
    public class UpdateTodoHandler(ITodoRepository todoRepository) : IRequestHandler<UpdateTodoComand, Unit>
    {
        public async Task<Unit> Handle(UpdateTodoComand request, CancellationToken cancellationToken)
        {
            var todo = await todoRepository.GetByIdAsync(request.TodoId);
            if (todo == null)
                throw new KeyNotFoundException($"Todo with ID {request.TodoId} not found.");

            todo.Update(request.Title, request.Priority, request.Deadline);

            await todoRepository.UpdateAsync(todo);

            return Unit.Value; 
        }

    }
}