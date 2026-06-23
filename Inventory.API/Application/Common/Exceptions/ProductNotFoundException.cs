namespace Inventory.API.Application.Common.Exceptions;

public class ProductNotFoundException : ApplicationException
{
    public ProductNotFoundException(Guid productId) 
        : base($"Product with ID {productId} not found.") { }
}
