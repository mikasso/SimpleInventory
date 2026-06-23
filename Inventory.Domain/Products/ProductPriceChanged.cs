using Inventory.Domain.SeedWork;

namespace Inventory.Domain.Products
{
    public record ProductPriceChanged(Guid productId) : IDomainEvent;
}
