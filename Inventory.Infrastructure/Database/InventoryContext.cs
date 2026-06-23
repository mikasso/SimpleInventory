using Inventory.Domain;
using Inventory.Domain.Customers;
using Inventory.Domain.Customers.Orders;
using Inventory.Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Database
{
    public class InventoryContext : DbContext, IUnitOfWork
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderPosition> OrderPositions { get; set; }

        public InventoryContext(DbContextOptions options) : base(options)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(InventoryContext).Assembly);
        }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //    modelBuilder.ApplyConfigurationsFromAssembly()

        //    modelBuilder.Entity<OrderPosition>()
        //        .Property<Guid>("OrderId");
        //    modelBuilder.Entity<OrderPosition>()
        //        .HasKey("OrderId", "ProductId");

        //    modelBuilder.Entity<Order>()
        //        .HasMany(o => o.Positions)
        //        .WithOne()
        //        .HasForeignKey("OrderId");

        //    modelBuilder.Entity<Order>()
        //        .Ignore(x => x.Discount);

        //    modelBuilder.Entity<OrderPosition>()
        //        .HasOne(op => op.Product)
        //        .WithMany()
        //        .HasForeignKey("ProductId");
            
        //}
    }
}
