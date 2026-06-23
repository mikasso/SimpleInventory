namespace Inventory.Domain.SeedWork
{
    public interface IDomainEventPublisher
    {
        Task DispatchAsync(IEnumerable<IDomainEvent> events);
    }
}
