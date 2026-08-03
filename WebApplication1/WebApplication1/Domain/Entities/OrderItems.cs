using Newtonsoft.Json;

namespace WebApplication1.Domain.Entities
{
    public class OrderItems 
    {
        public Guid Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public Guid OrderId { get; set; }

        [JsonIgnore] 
        public Orders? Order { get;  set; } = null;

        public decimal Total => Quantity * Price;

        private OrderItems() { }

        public OrderItems(string productName, int quantity, decimal price)
        {
            Id = Guid.NewGuid();
            ProductName = productName;
            Quantity = quantity;
            Price = price;
        }

    }

}