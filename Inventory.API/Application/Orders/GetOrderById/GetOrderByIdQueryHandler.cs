using Inventory.API.Application.Common.Exceptions;
using Inventory.Domain.Customers.Orders;
using Mediator.Net.Context;
using Mediator.Net.Contracts;

namespace Inventory.API.Application.Orders.GetOrderById
{
    public class GetOrderByIdQueryHandler : IRequestHandler<GetOrderByIdQuery, OrderDto>
    {
        private readonly IOrderRepository _repository;

        public GetOrderByIdQueryHandler(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task<OrderDto> Handle(IReceiveContext<GetOrderByIdQuery> context, CancellationToken cancellationToken)
        {
            Guid orderId = context.Message.OrderId;
            var order = await _repository.GetByIdAsync(orderId);

            if (order == null) {
                throw new OrderNotFoundException(orderId);
            }

            return OrderDtoMapper.MapToOrderDto(order);
        }
    }
}
