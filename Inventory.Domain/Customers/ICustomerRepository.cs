using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Domain.Customers
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetByIdAsync(Guid id);
    }
}
