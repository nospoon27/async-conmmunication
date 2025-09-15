using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Ordering.App.Domain.Entities;

namespace Ordering.App.Persistence.Context.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(o => o.Id);

        builder.Property(o => o.CustomerEmail).IsRequired();

        builder.Property(o => o.CancellationReason)
            .HasMaxLength(255);
    }
}