using Mediator.Net.Contracts;

namespace Inventory.API.Application.Orders.RecalculatePriceForOrdersWithProduct
{
    public record RecalculateOrdersWithProductCommand(Guid productId) : ICommand;
}
