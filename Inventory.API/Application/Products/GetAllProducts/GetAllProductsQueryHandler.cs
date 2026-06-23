using Inventory.API.DTOs;
using Inventory.Domain.Products;
using Mediator.Net.Context;
using Mediator.Net.Contracts;

namespace Inventory.API.Application.Products.GetAllProducts
{
    public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, ProductList>
    {
        private readonly IProductRepository _productRepository;

        public GetAllProductsQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ProductList> Handle(IReceiveContext<GetAllProductsQuery> context, CancellationToken cancellationToken)
        {
            var products = await _productRepository.GetAllAsync();
            var productsDto = products.Select(ProductDtoMapper.Map).ToList();
            return new ProductList(productsDto);
        }
    }
}
