using TodoApp.Application.Interfaces;
using TodoApp.Domain.Enums;


namespace TodoApp.Domain.Entities;

public partial class TodoItems : IEntityDateTime
{
    public readonly record struct Id
    {
        public Id(long value)
        {
            Value = value;
        }
        public long Value { get; }
    }
    public Id TodoItemsId { get; private set; }
    public string? Title { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public string Notify { get; private set; } = string.Empty;
    public bool IsCompleted { get; private set; }
    public PriorityLevel Priority { get; private set; }
    public DateTime? Deadline { get; private set; }
    public string? CommentCount { get; private set; }
    public Id UserId { get; private set; }
    public User? User { get; private set; }
    public Id? ParentId { get; private set; }
    public Status Status { get; private set; }
    public List<TodoItems> SubTasks { get; private set; } = new();
    public DateTime CreatedTime { get ; set ; }
    public DateTime? UpdatedTime { get ; set ; }

    public void Update(string title, PriorityLevel priority,string description, DateTime? deadline,Status status)
    {
        Title = title;
        Priority = priority;
        Deadline = deadline;
        Description = description;
        Status = status ;
    }
    public void MarkAsDone() => IsCompleted = true;
    public void SetDeadline(DateTime deadline) => Deadline = deadline;
}