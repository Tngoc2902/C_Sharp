using TodoApp.Domain.Enums;

namespace TodoApp.API.Controllers
{
    public class CreateTodoRequest
    {
        public string Title { get; set; } = string.Empty;
        public PriorityLevel Priority { get; set; }
        public Guid UserId { get; set; }
        public DateTime? Deadline { get; set; }
    }
}
