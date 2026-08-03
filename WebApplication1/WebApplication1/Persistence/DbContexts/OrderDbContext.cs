using Microsoft.EntityFrameworkCore;
using WebApplication1.Domain.Entities;

namespace WebApplication1.Persistence.DbContext
{
    public class OrDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="options"></param>
        public OrDbContext(DbContextOptions<OrDbContext> options) : base(options) { }

        public virtual DbSet<Orders> Orders => Set<Orders>();

        public virtual DbSet<OrderItems> OrderItems => Set<OrderItems>();
    
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Orders>(entity =>
            {
                entity.HasKey(o => o.Id);

                entity.HasMany(o => o.Items)
                    .WithOne()
                    .HasForeignKey("OrderId")
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<OrderItems>(entity =>
            {
                entity.HasKey(oi => oi.Id);
                entity.Property(oi => oi.ProductName).IsRequired();
                entity.Property(oi => oi.Price).HasColumnType("decimal(18,2)");
                entity.Property(oi => oi.Quantity).IsRequired();
            });

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Orders>()
                .HasMany(o => o.Items)
                .WithOne(i => i.Order)
                .HasForeignKey(i => i.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Orders>().Property<object>(o => o.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        }
    }
}