using Inventory.API.Application.Common.Exceptions;
using Inventory.Infrastructure.ReadDatabase;
using Inventory.Infrastructure.ReadDatabase.Models;
using Mediator.Net.Context;
using Mediator.Net.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Inventory.API.Application.Orders.GetOrderById
{
    public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto>
    {
        private readonly InventoryReadContext _context;

        public GetOrderByIdQueryHandler(InventoryReadContext context)
        {
            _context = context;
        }

        public async Task<OrderDto> Handle(IReceiveContext<GetOrderByIdQuery> context, CancellationToken cancellationToken)
        {
            Guid orderId = context.Message.OrderId;
            var order = await _context.Orders
                .Include(x => x.Positions)
                .ThenInclude(x => x.Product)
                .FirstOrDefaultAsync(x => x.Id == orderId, cancellationToken);

            if (order == null)
            {
                throw new OrderNotFoundException(orderId);
            }

            return OrderDtoMapper.MapToOrderDto(order);
        }
    }
}
