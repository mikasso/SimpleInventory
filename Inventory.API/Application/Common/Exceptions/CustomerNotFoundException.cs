namespace Inventory.API.Application.Common.Exceptions;

public class CustomerNotFoundException : ApplicationException
{
    public CustomerNotFoundException(Guid customerId) 
        : base($"Customer with ID {customerId} not found.") { }
}
