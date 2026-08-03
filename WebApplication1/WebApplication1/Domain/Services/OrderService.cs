using WebApplication1.Application.Interfaces;
using WebApplication1.Domain.Entities;

namespace WebApplication1.Domain.Services
{
    public class OrderService(IOrderRepository repo)
    {
        public async Task<Guid> CreateOrderAsync(List<(string name, int qty, decimal price)> items)
        {
            var order = new Orders(Guid.NewGuid());
            foreach (var item in items)
                order.AddItem(item.name, item.qty, item.price);

            await repo.AddAsync(order);
            await repo.SaveChangesAsync();

            return order.Id;
        }

        public async Task<List<Orders>> GetAllAsync() => await repo.GetAllAsync();
        public async Task<Orders?> GetByIdAsync(Guid id) => await repo.GetByIdAsync(id);

        public async Task<bool> UpdateOrderAsync(Guid id, List<(string name, int qty, decimal price)> items)
        {
            var order = await repo.GetByIdAsync(id);
            if (order == null) return false;

            var updatedItems = items.Select(i => new OrderItems(i.name, i.qty, i.price)).ToList();
            order.UpdateItems(updatedItems);

            await repo.UpdateAsync(order);
            await repo.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteOrderAsync(Guid id)
        {
            var existing = await repo.GetByIdAsync(id);
            if (existing == null) return false;
            await repo.DeleteAsync(id);
            await repo.SaveChangesAsync();
            return true;
        }
    }

}
