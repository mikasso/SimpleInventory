using Inventory.Domain.Customers;
using Inventory.Domain.Customers.Orders;
using Inventory.Domain.Discounts;
using Inventory.Domain.Products;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;

namespace Inventory.Infrastructure.Database
{
    internal class ProductEntityTypeConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(b => b.Id);
            builder.Property(x => x.Name).IsRequired();
            builder.Property(x => x.Stock).IsRequired();
            builder.Property(x => x.Price).IsRequired();
            builder.Property(x => x.Description).IsRequired();
        }
    }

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