using Mediator.Net.Contracts;

namespace Inventory.API.Application.Products.IncreaseProductStock
{
    public record IncreaseStockCommand(decimal toAdd) : ICommand;
}
