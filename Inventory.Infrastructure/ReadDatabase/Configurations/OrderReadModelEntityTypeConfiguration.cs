using Inventory.Domain.Discounts;
using Inventory.Infrastructure.ReadDatabase.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;

namespace Inventory.Infrastructure.ReadDatabase.Configurations
{
    internal class OrderReadModelEntityTypeConfiguration : IEntityTypeConfiguration<OrderReadModel>
    {
        public void Configure(EntityTypeBuilder<OrderReadModel> builder)
        {
            builder.ToTable("Orders");
            builder.HasKey(x => x.Id);
            builder.Ignore(x => x.Value);
            builder.Property(x => x.Discount)
                .HasConversion(
                    v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                    v => JsonSerializer.Deserialize<Discount>(v, (JsonSerializerOptions)null))
                .IsRequired();

            builder.HasMany(x => x.Positions)
                .WithOne(x => x.Order)
                .HasForeignKey(x => x.OrderId);
        }
    }

    internal class OrderPositionReadModelEntityTypeConfiguration : IEntityTypeConfiguration<OrderPositionReadModel>
    {
        public void Configure(EntityTypeBuilder<OrderPositionReadModel> builder)
        {
            builder.ToTable("OrderPositions");
            builder.HasKey(x => new { x.OrderId, x.ProductId });

            builder.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId);
        }
    }
}
