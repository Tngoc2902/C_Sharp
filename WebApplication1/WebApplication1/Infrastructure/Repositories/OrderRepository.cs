using Microsoft.EntityFrameworkCore;
using WebApplication1.Application.Interfaces;
using WebApplication1.Domain.Entities;

using WebApplication1.Persistence.DbContext;

namespace WebApplication1.Infrastructure.Repositories
{
public class OrderRepository(OrDbContext context) : IOrderRepository
{
    private IOrderRepository _orderRepositoryImplementation;

    public async Task AddAsync(Orders order) => await context.Orders.AddAsync(order);
    public async Task DeleteAsync(Guid id)
    {
        var entity = await context.Orders.FindAsync(id);
        if (entity != null) context.Orders.Remove(entity);
    }
    public async Task<List<Orders>> GetAllAsync() => await context.Orders.Include(o => o.Items).ToListAsync();
    public async Task<Orders?> GetByIdAsync(Guid id) => await context.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
    public Task SaveChangesAsync() => context.SaveChangesAsync();
    public Task UpdateAsync(Orders order)
    {
        context.Orders.Update(order);
        return Task.CompletedTask;
    }
}
}
