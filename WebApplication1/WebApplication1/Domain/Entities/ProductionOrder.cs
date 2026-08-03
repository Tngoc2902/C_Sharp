using WebApplication1.Domain.Enums;

namespace WebApplication1.Domain.Entities;

public class ProductionOrder
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string ProductOrderCode { get; set; } = string.Empty;

    public ProductionStatus Status { get; set; } = ProductionStatus.Draft;

    public List<ProductionItem> Items { get; set; } = new();

    public void AddItem(string code, string name, int contactId)
    {
        Items.Add(new ProductionItem
        {
            ProductCode = code,
            ProductName = name,
            ContactId = contactId,
            ProductionOrderId = this.Id
        });
    }

}