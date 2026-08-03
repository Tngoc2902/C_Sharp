using System.Globalization;
using TodoApp.Application.Interfaces;

namespace TodoApp.Domain.Entities
{
    public class Notifications : IEntityDateTime
    {
        public readonly record struct Id
        {
            public Id(long value)
            {
                Value = value;
            }
            public long Value { get; }
            public override string ToString() => Value.ToString(CultureInfo.InvariantCulture);
        }
        public Id NotificationId { get; set; }
        public Id TodoItemsId { get; set; }
        public string Message { get; set; } = string.Empty;
        public Id UserId { get; set; }
        public DateTime CreatedTime { get; set; }
        public DateTime? UpdatedTime { get; set; }
        // Constructor
        public Notifications() { }
        public Notifications(string message, Id userId,Id todoItemId)
        {
            Message = message;
            UserId = userId;
            TodoItemsId = todoItemId;
            CreatedTime = DateTime.UtcNow;
        }
    }
}
