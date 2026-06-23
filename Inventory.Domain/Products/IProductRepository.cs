using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Domain.Products
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(Guid id);
        Task<List<Product>> GetAllAsync();
        Task AddAsync(Product product);
    }
}
