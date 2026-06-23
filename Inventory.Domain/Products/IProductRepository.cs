using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Domain.Products
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllAsync();

        Task AddAsync(Product product);
        Task<Product?> GetByIdAsync(Guid id);
    }
}
