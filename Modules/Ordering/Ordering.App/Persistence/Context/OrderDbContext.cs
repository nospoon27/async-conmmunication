using Microsoft.EntityFrameworkCore;
using Ordering.App.Domain.Entities;

namespace Ordering.App.Persistence.Context;

public class OrderDbContext : DbContext
{
    public OrderDbContext(
        DbContextOptions<OrderDbContext> options) : base(options)
    {
    }

    public DbSet<Order> Orders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrderDbContext).Assembly);
        
        base.OnModelCreating(modelBuilder);
    }
}