

using Mediator.Net.Context;
using Mediator.Net.Contracts;

namespace Inventory.API.Application.Products.ChangeProductPrice
{
    public class ChangeProductPriceCommandHandler : ICommandHandler<ChangeProductPriceCommand>
    {
        public Task Handle(IReceiveContext<ChangeProductPriceCommand> context, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
