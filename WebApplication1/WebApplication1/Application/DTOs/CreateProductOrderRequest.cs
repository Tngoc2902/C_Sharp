namespace WebApplication1.Application.DTOs
{
    public class CreateProductOrderRequest
    {
        public string OrderCode { get; set; } = string.Empty;

        public List<ProductItemDto> Items { get; set; } = new();

        public class ProductItemDto
        {
            public string ProductCode { get; set; } = string.Empty;
            public string ProductName { get; set; } = string.Empty;
            public int ContactId { get; set; }
        }
    }
}
