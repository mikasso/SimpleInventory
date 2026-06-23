using Inventory.Infrastructure.ReadDatabase.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Infrastructure.ReadDatabase
{
    public class InventoryReadContext : DbContext
    {
        public InventoryReadContext(DbContextOptions<InventoryReadContext> options): base(options) { }

        public DbSet<ProductReadModel> Products { get; set; }
        public DbSet<OrderReadModel> Orders { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(InventoryReadContext).Assembly,
                ReadConfigurationsFilter);
        }

        private static bool ReadConfigurationsFilter(Type type) =>
            type.FullName?.Contains(nameof(ReadDatabase)) ?? false;
    }
}
