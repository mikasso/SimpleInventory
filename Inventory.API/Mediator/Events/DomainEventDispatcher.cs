using Inventory.API.Application.Orders.RecalculatePriceForOrdersWithProduct;
using Inventory.Domain.Products;
using Mediator.Net;
using Mediator.Net.Context;
using Mediator.Net.Contracts;

namespace Inventory.API.Mediator.Events
{
    public class DomainEventDispatcher : IEventHandler<DomainEventAdapter>
    {
        private readonly IMediator _mediator;
        private readonly ILogger<DomainEventDispatcher> _logger;

        public DomainEventDispatcher(IMediator mediator, ILogger<DomainEventDispatcher> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        public async Task Handle(IReceiveContext<DomainEventAdapter> context, CancellationToken cancellationToken)
        {
            var @event = context.Message.Event;
            if (@event is ProductPriceChanged e)
            {
                await _mediator.SendAsync(new RecalculateOrdersWithProductCommand(e.productId));
            }
            else
            {
                _logger.LogWarning($"No handler was matched for DomainEvent {@event.GetType()}.");
            }
        }
    }
}
