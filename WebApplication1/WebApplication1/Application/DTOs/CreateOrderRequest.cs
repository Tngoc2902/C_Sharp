
using System.ComponentModel.DataAnnotations;


namespace WebApplication1.Application.DTOs
{
    public class CreateOrderRequest
    {
        [Required]
        public List<OrderItemDto> Items { get; set; } = new();
    }


    public class OrderItemDto
    {
        [Required] public string ProductName { get; set; } = string.Empty;
        [Range(1, int.MaxValue)] public int Quantity { get; set; }
        [Range(0.01, double.MaxValue)] public decimal Price { get; set; }
    }
}
