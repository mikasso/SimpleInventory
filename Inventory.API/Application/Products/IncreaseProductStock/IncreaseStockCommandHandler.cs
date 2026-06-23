using Mediator.Net.Context;
using Mediator.Net.Contracts;

namespace Inventory.API.Application.Products.IncreaseProductStock
{
    public class IncreaseStockCommandHandler : ICommandHandler<IncreaseStockCommand>
    {
        public Task Handle(IReceiveContext<IncreaseStockCommand> context, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
