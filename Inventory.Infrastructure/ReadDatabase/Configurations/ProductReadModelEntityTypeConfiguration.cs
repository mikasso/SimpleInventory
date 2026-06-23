using Inventory.Domain.Customers;
using Inventory.Domain.Customers.Orders;
using Inventory.Domain.Discounts;
using Inventory.Domain.Products;
using Inventory.Infrastructure.ReadDatabase.Models;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Text.Json;

namespace Inventory.Infrastructure.ReadDatabase.Configurations
{
    internal class ProductReadModelEntityTypeConfiguration : IEntityTypeConfiguration<ProductReadModel>
    {
        public void Configure(EntityTypeBuilder<ProductReadModel> builder)
        {
            builder.HasKey(b => b.Id);    
        }
    }
}