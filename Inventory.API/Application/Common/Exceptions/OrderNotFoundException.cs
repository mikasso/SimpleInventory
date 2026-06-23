namespace Inventory.API.Application.Common.Exceptions;

public class OrderNotFoundException : ApplicationException
{
    public OrderNotFoundException(Guid orderId)
        : base($"Order with ID {orderId} not found.") { }
}