using Inventory.API.Application.Products;
using Mediator.Net.Contracts;

namespace Inventory.API.DTOs
{
    public record ProductList(List<ProductDto> Products) : IResponse;
}
