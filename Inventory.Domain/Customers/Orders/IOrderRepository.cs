using Inventory.Domain.Customers.Orders;

namespace Inventory.Domain.Customers.Orders
{
    public interface IOrderRepository
    {
        Task<Order?> GetByIdAsync(Guid id);
        Task<List<Order>> GetOrdersWithProductAsync(Guid productId);
    }
}
