using Inventory.Domain.Customers;
using Inventory.Domain.Customers.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Inventory.Infrastructure.WriteDatabase.Configurations
{
    internal class CustomerEntityTypeConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.HasKey(b => b.Id);
            builder.Property(x => x.FullName).IsRequired();
            builder.Property(x => x.Location).IsRequired();
            builder.HasMany<Order>(x => x.Orders)
                .WithOne()
                .IsRequired();
        }
    }
}