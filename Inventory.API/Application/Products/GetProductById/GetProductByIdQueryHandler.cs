using Inventory.API.Application.Common.Exceptions;
using Inventory.Domain.Products;
using Mediator.Net.Context;
using Mediator.Net.Contracts;

namespace Inventory.API.Application.Products.GetProductById
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto>
    {
        private readonly IProductRepository _productRepository;

        public GetProductByIdQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<ProductDto> Handle(IReceiveContext<GetProductByIdQuery> context, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(context.Message.ProductId);
            if (product == null)
            {
                throw new ProductNotFoundException(context.Message.ProductId);
            }

            return ProductDtoMapper.Map(product);
        }
    }
}
