using Inventory.Domain.Customers.Orders;
using Inventory.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Inventory.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly InventoryContext _context;

        public OrderRepository(InventoryContext context)
        {
            _context = context;
        }

        public async Task<Order?> GetByIdAsync(Guid id)
        {
            return await _context.Orders
                .Include(x => x.Positions)
                .ThenInclude(x => x.Product)
                .FirstOrDefaultAsync(o => o.Id == id);
        }
    }
}
