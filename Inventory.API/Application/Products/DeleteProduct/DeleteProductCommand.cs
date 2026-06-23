using Mediator.Net.Contracts;

namespace Inventory.API.Application.Products.DeleteProduct
{
    public record DeleteProductCommand(Guid Id) : ICommand;
}
