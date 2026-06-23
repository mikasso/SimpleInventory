using Mediator.Net.Context;
using Mediator.Net.Contracts;

namespace Inventory.API.Application.Products.UpdateProductDetails
{
    public class UpdateProductDetailsCommandHandler : ICommandHandler<UpdateProductDetailsCommand>
    {
        public Task Handle(IReceiveContext<UpdateProductDetailsCommand> context, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}