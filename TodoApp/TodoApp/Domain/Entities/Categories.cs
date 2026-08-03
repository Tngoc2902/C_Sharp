using TodoApp.Application.Interfaces;

namespace TodoApp.Domain.Entities
{
    public class Categories: IEntityDateTime
    {
        public readonly record struct Id
        {
            public Id(long value)
            {
                Value = value;
            }
            public long Value { get; }
        }
        public Id CategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid UserId { get; set; } = Guid.Empty;
        public DateTime CreatedTime { get; set; }
        public DateTime? UpdatedTime { get; set; } 
        public ICollection<TodoItems> TodoItems { get; set; } = new List<TodoItems>();
        
        // Constructor
        public Categories() { }
        public Categories(string name, Guid userId)
        {
            Name = name;
            UserId = userId;
        }
    }
}
