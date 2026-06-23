using Inventory.API.Application.Common.Exceptions;
using Inventory.Infrastructure.ReadDatabase;
using Mediator.Net.Context;
using Mediator.Net.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.Application.Products.GetProductById
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto>
    {
        private readonly InventoryReadContext _context;

        public GetProductByIdQueryHandler(InventoryReadContext context)
        {
            _context = context;
        }

        public async Task<ProductDto> Handle(IReceiveContext<GetProductByIdQuery> context, CancellationToken cancellationToken)
        {
            var product = await _context.Products
                .Where(x => !x.IsDeleted)
                .FirstOrDefaultAsync(x => x.Id == context.Message.ProductId, cancellationToken);

            if (product == null)
            {
                throw new ProductNotFoundException(context.Message.ProductId);
            }

            return ProductDtoMapper.Map(product);
        }
    }
}
