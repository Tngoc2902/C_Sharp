using WebApplication1.Domain.Entities;

namespace WebApplication1.Application.Interfaces
{
    public interface IOrderRepository
    {
        Task<Orders?> GetByIdAsync(Guid id);
        Task<List<Orders>> GetAllAsync();
        Task AddAsync(Orders order);
        Task UpdateAsync(Orders order);
        Task DeleteAsync(Guid id);
        Task SaveChangesAsync();
    }
}
