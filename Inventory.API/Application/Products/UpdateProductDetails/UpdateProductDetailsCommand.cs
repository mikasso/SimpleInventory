using Mediator.Net.Contracts;

namespace Inventory.API.Application.Products.UpdateProductDetails
{
    public record UpdateProductDetailsCommand(string name, string description) : ICommand;
}