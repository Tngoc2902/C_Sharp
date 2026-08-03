using TodoApp.Domain.Enums;

namespace TodoApp.API.DTOs
{
    public class UpdateTodoRequest
    {
        public string Title { get; set; } = string.Empty;
        public PriorityLevel Priority { get; set; }
        public DateTime? Deadline { get; set; }
        public Guid UserId { get; set; }
    }
}
