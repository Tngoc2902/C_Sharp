using TodoApp.Domain.Enums;

namespace TodoApp.Application.DTOs;
public class TodoItemDto
{

    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public PriorityLevel Priority { get; set; }
    public DateTime? Deadline { get; set; }
    public int OrderIndex { get; set; }
    public Guid UserId { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? ParentId { get; set; }

    public List<TodoItemOrderDto> SubTasks { get; set; } = [];

}

