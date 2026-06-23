using Mediator.Net.Contracts;

namespace Inventory.API.Application.Products.ChangeProductPrice
{
    public record ChangeProductPriceCommand(Guid Id, decimal NewPrice) : ICommand;
}
