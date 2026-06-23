using Inventory.Domain.Products;
using Inventory.Infrastructure.ReadDatabase.Models;

namespace Inventory.API.Application.Products
{
    public static class ProductDtoMapper
    {
        public static ProductDto Map(Product product)
        {
            return new ProductDto()
            {
                Id = product.Id,
                Description = product.Description,
                Name = product.Name,
                UnitPrice = product.Price,
                Stock = product.Stock,
            };
        }

        public static ProductDto Map(ProductReadModel product)
        {
            return new ProductDto()
            {
                Id = product.Id,
                Description = product.Description,
                Name = product.Name,
                UnitPrice = product.Price,
                Stock = product.Stock,
            };
        }
    }
}
