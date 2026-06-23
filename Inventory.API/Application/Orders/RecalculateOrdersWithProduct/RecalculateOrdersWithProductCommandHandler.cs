using Inventory.Domain;
using Inventory.Domain.Customers.Orders;
using Mediator.Net.Context;
using Mediator.Net.Contracts;

namespace Inventory.API.Application.Orders.RecalculatePriceForOrdersWithProduct
{
    public class RecalculateOrdersWithProductCommandHandler : ICommandHandler<RecalculateOrdersWithProductCommand>
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;

        public RecalculateOrdersWithProductCommandHandler(IOrderRepository orderRepository, IUnitOfWork unitOfWork)
        {
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(IReceiveContext<RecalculateOrdersWithProductCommand> context, CancellationToken cancellationToken)
        {
            var command = context.Message;
            var orders = await _orderRepository.GetOrdersWithProductAsync(command.productId);
            foreach (var order in orders) {
                order.CalculateOrderValue();
            }
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
