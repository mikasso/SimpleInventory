using Mediator.Net.Contracts;

namespace Inventory.API.Application.Products.DecreaseProductStock
{
    public record DecreaseStockCommand(Guid Id, int Quantity) : ICommand;
}
