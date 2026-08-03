using Microsoft.EntityFrameworkCore;
using WebApplication1.Domain.Entities;

namespace WebApplication1.Persistence.DbContext;

public class ProductItemContext(DbContextOptions<ProductItemContext> options) : Microsoft.EntityFrameworkCore.DbContext(options)
{
    public DbSet<ProductionOrder> ProductionOrders => Set<ProductionOrder>();
    public DbSet<ProductionItem> ProductionItems => Set<ProductionItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductionOrder>()
            .HasMany(o => o.Items)
            .WithOne(i => i.ProductionOrder)
            .HasForeignKey(i => i.ProductionOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ProductionOrder>()
            .Property(p => p.Status)
            .HasConversion<int>();
    }
}