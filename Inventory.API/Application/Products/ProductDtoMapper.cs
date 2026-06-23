using Inventory.Domain.Products;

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
                Price = product.Price,
                Stock = product.Stock,
            };
        }
    }
}
