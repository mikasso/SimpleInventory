using Mediator.Net.Contracts;

namespace Inventory.API.Application.Orders.GetOrderById
{
    public record GetOrderByIdQuery(Guid OrderId) : IRequest;
}
