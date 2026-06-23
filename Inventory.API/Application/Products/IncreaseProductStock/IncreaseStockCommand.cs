using Mediator.Net.Contracts;

namespace Inventory.API.Application.Products.IncreaseProductStock
{
    public record IncreaseStockCommand(Guid Id, int Quantity) : ICommand;
}
