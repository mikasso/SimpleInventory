using Mediator.Net.Contracts;

namespace Inventory.API.Application.Products.CreateProduct
{
    public record CreateProductCommand(string Name, string Description, decimal Price, int Stock): ICommand;
}
