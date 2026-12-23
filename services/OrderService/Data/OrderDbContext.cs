using Microsoft.EntityFrameworkCore;
using OrderService.Models;

namespace OrderService.Data;

public class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options) : base(options) { }

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.Property(o => o.CustomerName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(o => o.TotalPrice)
                .HasPrecision(10, 2);

            entity.HasMany(o => o.Items)
                .WithOne()
                .HasForeignKey(i => i.OrderId);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.Property(i => i.BookTitle)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(i => i.UnitPrice)
                .HasPrecision(10, 2);
        });
    }
}