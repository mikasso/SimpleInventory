using Mediator.Net.Contracts;

namespace Inventory.API.Application.Products.GetProductById
{
    public record GetProductByIdQuery(Guid ProductId) : IRequest;
}
