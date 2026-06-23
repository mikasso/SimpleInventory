using Inventory.Domain.Customers.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inventory.Infrastructure.WriteDatabase.Configurations
{
    internal class OrderPositionEntityTypeConfiguration : IEntityTypeConfiguration<OrderPosition>
    {
        public void Configure(EntityTypeBuilder<OrderPosition> builder)
        {
            builder.Property<Guid>("OrderId");
            builder.HasKey("OrderId", "ProductId");
            builder.HasOne(op => op.Product)
                .WithMany()
                .HasForeignKey("ProductId");
        }
    }
}