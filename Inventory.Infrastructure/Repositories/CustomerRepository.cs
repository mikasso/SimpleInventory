using Inventory.Domain.Customers;
using Inventory.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Infrastructure.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly InventoryWriteContext _context;
        public CustomerRepository(InventoryWriteContext context)
        {
            _context = context;
        }

        public Task<Customer?> GetByIdAsync(Guid id)
        {
           return _context.Customers.FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
