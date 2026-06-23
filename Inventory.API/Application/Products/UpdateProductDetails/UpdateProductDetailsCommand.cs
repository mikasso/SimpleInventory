using Mediator.Net.Contracts;

namespace Inventory.API.Application.Products.UpdateProductDetails
{
    public record UpdateProductDetailsCommand(Guid Id, string Name, string Description) : ICommand;
}