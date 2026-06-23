using Inventory.Domain.Customers.Orders;
using Inventory.Domain.Discounts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;

namespace Inventory.Infrastructure.WriteDatabase.Configurations
{
    internal class OrderEntityTypeConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(b => b.Id);
            builder.Property(x => x.BaseValue).IsRequired();
            builder.Property(x => x.Value).IsRequired();
            builder.Property(x => x.OrderLocation).IsRequired();
            builder.HasMany(x => x.Positions)
                .WithOne()
                .HasForeignKey("OrderId")
                .IsRequired();

            // Configure Discount as JSON since it's abstract and polymorphic
            builder.Property(x => x.Discount)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => JsonSerializer.Deserialize<Discount>(v, (JsonSerializerOptions)null))
                .IsRequired();
        }
    }
}