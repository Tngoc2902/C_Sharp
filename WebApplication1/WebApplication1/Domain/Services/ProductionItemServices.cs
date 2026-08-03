using WebApplication1.Application.Interfaces;
using WebApplication1.Domain.Entities;

namespace WebApplication1.Domain.Services;

public class ProductionOrderService(IProductionOrderRepository repository)
{
    public async Task<Guid> CreateProductOrderAsync(string productCode, List<(string code, string name, int contactId)> items)
    {
        ArgumentNullException.ThrowIfNull(productCode);
        var order = new ProductionOrder { ProductOrderCode = productCode };

        foreach (var item in items)
            order.AddItem(item.code, item.name, item.contactId);

        await repository.AddAsync(order);
        await repository.SaveChangesAsync();

        return order.Id;
    }
    public async Task<List<ProductionOrder>> GetProductionItem(ProductionOrder productionId) => await repository.GetAllAsync();
    public async Task<List<ProductionOrder>> GetAllAsync() => await repository.GetAllAsync();

    public async Task<ProductionOrder?> GetByIdAsync(Guid id) => await repository.GetByIdAsync(id);

    public async Task<bool> UpdateOrderStatusAsync(Guid id)
    {
        var order = await repository.GetByIdAsync(id);
        if (order == null) return false;
        await repository.UpdateAsync(order);
        await repository.SaveChangesAsync();

        return true;
    }
        
    public async Task<bool> DeleteOrderAsync(Guid id)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing == null) return false;

        await repository.DeleteAsync(id);
        await repository.SaveChangesAsync();

        return true;
    }
}