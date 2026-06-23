using Mediator.Net.Contracts;

namespace Inventory.API.Application.Orders.CreateOrder
{
    public record CreateOrderCommand(Guid CustomerId, List<OrderProductItem> Positions) : ICommand;
}
