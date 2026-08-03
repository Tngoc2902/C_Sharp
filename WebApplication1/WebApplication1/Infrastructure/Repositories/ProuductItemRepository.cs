using Microsoft.EntityFrameworkCore;
using WebApplication1.Application.Interfaces;
using WebApplication1.Domain.Entities;
using WebApplication1.Persistence.DbContext;

namespace WebApplication1.Infrastructure.Repositories
{
    public class ProductionOrderRepository(ProductItemContext context) : IProductionOrderRepository
    {
        private readonly ProductItemContext _context = context;

        public async Task AddAsync(ProductionOrder order)
        {
            await _context.ProductionOrders.AddAsync(order);
        }

        public async Task DeleteAsync(Guid id)
        {
            var entity = await _context.ProductionOrders.FindAsync(id);
            if (entity != null)
                _context.ProductionOrders.Remove(entity);
        }

        public async Task<List<ProductionOrder>> GetAllAsync()
        {
            return await _context.ProductionOrders
                .Include(o => o.Items)
                .ToListAsync();
        }

        public async Task<ProductionOrder?> GetByIdAsync(Guid id)
        {
            return await _context.ProductionOrders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public Task SaveChangesAsync()
        {
            return _context.SaveChangesAsync();
        }

        public Task UpdateAsync(ProductionOrder order)
        {
            _context.ProductionOrders.Update(order);
            return Task.CompletedTask;
        }


    }
}