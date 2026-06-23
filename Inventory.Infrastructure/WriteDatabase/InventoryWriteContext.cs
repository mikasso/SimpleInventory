using Inventory.Domain;
using Inventory.Domain.Customers;
using Inventory.Domain.Customers.Orders;
using Inventory.Domain.Products;
using Inventory.Domain.SeedWork;
using Inventory.Infrastructure.ReadDatabase;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Database
{
    public class InventoryWriteContext : DbContext, IUnitOfWork
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderPosition> OrderPositions { get; set; }

        private readonly IDomainEventPublisher _publisher;

        public InventoryWriteContext(DbContextOptions<InventoryWriteContext> options, IDomainEventPublisher publisher) : base(options)
        {
            _publisher = publisher;
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var domainEvents = ChangeTracker
                .Entries<Entity>()
                .SelectMany(x => x.Entity.DomainEvents)
                .ToList();

            await _publisher.DispatchAsync(domainEvents);

            var result = await base.SaveChangesAsync(cancellationToken);

            ClearDomainEvents();

            return result;
        }

        private void ClearDomainEvents()
        {
            ChangeTracker
                .Entries<Entity>()
                .ToList()
                .ForEach(e => e.Entity.ClearDomainEvents());
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(InventoryWriteContext).Assembly,
                WriteConfigurationsFilter);
        }

        private static bool WriteConfigurationsFilter(Type type) =>
            type.FullName?.Contains(nameof(WriteDatabase.Configurations)) ?? false;
    }
}
