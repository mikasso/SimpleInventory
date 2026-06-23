using Inventory.Domain.SeedWork;
using Mediator.Net;

namespace Inventory.API.Mediator.Events
{
    public class DomainEventPublisher : IDomainEventPublisher
    {
        private readonly IMediator _mediator;

        public DomainEventPublisher(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task DispatchAsync(IEnumerable<IDomainEvent> events)
        {
            foreach (var domainEvent in events)
            {
                await _mediator.PublishAsync(new DomainEventAdapter(domainEvent));
            }
        }
    }
}
