using MediatR;
using Microsoft.AspNetCore.Mvc;
using TodoApp.Application.DTOs;
using TodoApp.Application.Queries;
using TodoApp.Infrastructure.Caching;
using TodoApp.Application.Commands;
using TodoApp.API.DTOs;

namespace TodoApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController(IMediator mediator, RedisTodoCacheService cacheService) : ControllerBase
    {
        [HttpGet("{userId}")]
        public async Task<ActionResult<List<TodoItemDto>>> GetTodoItems(Guid userId)
        {
            var cachedTodo = await cacheService.GetCachedTodosAsync(userId);
            if (cachedTodo != null) return Ok(cachedTodo);
            var todo = await mediator.Send(new GetTodosByUserQuery(userId));
            await cacheService.SetCachedTodosAsync(userId, todo);
            return Ok(todo);
        }
        [HttpGet("{todoId}/subtasks")]
        public async Task<ActionResult<List<TodoItemDto>>> GetSubTasks(Guid todoId)
        {
            var subtasks = await mediator.Send(new GetSubTasksByParentIdQuery(todoId));
            return Ok(subtasks);
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> CreateTodoTask([FromBody] CreateTodoRequest request)
        {
            var command = new CreateTodoCommand(
                request.Title,
                request.Priority,
                request.UserId,
                request.Deadline
                );
            var id = await mediator.Send(command);
            await cacheService.InvalidateCache(request.UserId);
            return Ok(id);
        }

        [HttpPut("{todoId}")]
        public async Task<IActionResult> Update(Guid todoId, [FromBody] UpdateTodoRequest request)
        {
            var command = new UpdateTodoComand(
                todoId,
                request.Title,
                request.Priority,
                request.Deadline
            );

            await mediator.Send(command);
            await cacheService.InvalidateCache(request.UserId);
            return NoContent();
        }

        [HttpDelete("{todoId}")]
        public async Task<ActionResult<List<TodoItemDto>>> DeleteTask(Guid todoId, [FromQuery] Guid userId)
        {
            await mediator.Send(new DeleteTodoCommand(todoId));
            await cacheService.InvalidateCache(userId);
            return NoContent();
        }

        [HttpPost("{rootId:guid}/subTask")]
        public async Task<IActionResult> CreateSubTask(Guid rootId, [FromBody] CreateSubTaskCommand command)
        {
            command = new CreateSubTaskCommand(
                command.Title,
                command.Priority,
                command.UserId,
                command.Deadline,
                command.ParentId ??
                rootId
            );
            var result = await mediator.Send(command);
            return Ok(result);
        }
    }
}
