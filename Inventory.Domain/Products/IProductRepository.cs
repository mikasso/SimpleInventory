using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Domain.Products
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(Guid id);
        Task AddAsync(Product product);
    }
}
