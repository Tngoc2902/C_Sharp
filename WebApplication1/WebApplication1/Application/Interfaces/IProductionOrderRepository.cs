using WebApplication1.Domain.Entities;

namespace WebApplication1.Application.Interfaces
{
    public interface IProductionOrderRepository
    {
        Task AddAsync(ProductionOrder order);
        Task DeleteAsync(Guid id);
        Task<List<ProductionOrder>> GetAllAsync();
        Task<ProductionOrder?> GetByIdAsync(Guid id);
        Task UpdateAsync(ProductionOrder order);
        Task SaveChangesAsync();
    }
}