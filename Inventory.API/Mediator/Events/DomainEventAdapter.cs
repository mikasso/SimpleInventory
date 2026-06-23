using Inventory.Domain.SeedWork;
using Mediator.Net.Contracts;

namespace Inventory.API.Mediator.Events
{
    public class DomainEventAdapter : IEvent
    {
        public IDomainEvent Event { get; }

        public DomainEventAdapter(IDomainEvent @event)
        {
            Event = @event;
        }
    }
}
