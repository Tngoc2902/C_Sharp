using WebApplication1.Application.Interfaces;

namespace WebApplication1.Domain.Entities
{
    public class Orders : IEntityWithTime
    {
        public Guid Id { get;  set; }
        public DateTime CreatedAt { get;  set; }
        public DateTime? UpDateAt { get; set; }

        public List<OrderItems> Items { get; set; } = new();

        public Orders(Guid id)
        {
            Id = id;
            CreatedAt = DateTime.UtcNow;
        }

        public void AddItem(string name, int quantity, decimal price)
        {
            Items.Add(new OrderItems(name, quantity, price));
        }

        public void UpdateItems(List<OrderItems> newItems)
        {
            Items = newItems;
        }
    }

}