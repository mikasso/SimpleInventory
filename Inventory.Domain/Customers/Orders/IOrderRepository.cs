using Inventory.Domain.Customers.Orders;

namespace Inventory.Domain.Customers.Orders
{
    public interface IOrderRepository
    {
        Task<Order?> GetByIdAsync(Guid id);
    }
}
