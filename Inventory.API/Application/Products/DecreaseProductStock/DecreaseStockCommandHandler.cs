using Mediator.Net.Context;
using Mediator.Net.Contracts;

namespace Inventory.API.Application.Products.DecreaseProductStock
{
    public class DecreaseStockCommandHandler : ICommandHandler<DecreaseStockCommand>
    {
        public Task Handle(IReceiveContext<DecreaseStockCommand> context, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
