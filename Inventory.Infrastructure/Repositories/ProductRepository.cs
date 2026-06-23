using Inventory.Domain.Products;
using Inventory.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly InventoryContext _context;

        public ProductRepository(InventoryContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
        }

        public Task<List<Product>> GetAllAsync()
        {
            return _context.Products.Where(x => !x.IsDeleted).ToListAsync();
        }

        public Task<Product?> GetByIdAsync(Guid id)
        {
            return _context.Products.SingleOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }
    }
}
