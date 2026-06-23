using Inventory.API.DTOs;
using Inventory.Infrastructure.ReadDatabase;
using Mediator.Net.Context;
using Mediator.Net.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.Application.Products.GetAllProducts
{
    public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, ProductList>
    {
        private readonly InventoryReadContext _context;

        public GetAllProductsQueryHandler(InventoryReadContext context)
        {
            _context = context;
        }

        public async Task<ProductList> Handle(IReceiveContext<GetAllProductsQuery> context, CancellationToken cancellationToken)
        {
            var products = await _context.Products.Where(x => !x.IsDeleted).ToListAsync();
            var productsDto = products.Select(ProductDtoMapper.Map).ToList();
            return new ProductList(productsDto);
        }
    }
}
