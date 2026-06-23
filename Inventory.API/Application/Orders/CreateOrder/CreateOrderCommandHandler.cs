using Inventory.API.Application.Common.Exceptions;
using Inventory.API.Application.Products;
using Inventory.Domain;
using Inventory.Domain.Customers;
using Inventory.Domain.Customers.Orders;
using Inventory.Domain.Discounts;
using Inventory.Domain.Products;
using Mediator.Net.Context;
using Mediator.Net.Contracts;

namespace Inventory.API.Application.Orders.CreateOrder
{
    public class CreateOrderCommandHandler : ICommandHandler<CreateOrderCommand, OrderDto>
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IProductRepository _productRepository;
        private readonly IDiscountService _discountService;
        private readonly IUnitOfWork _unitOfWork;

        public CreateOrderCommandHandler(ICustomerRepository customerRepository, IProductRepository productRepository, IUnitOfWork unitOfWork, IDiscountService discountService)
        {
            _customerRepository = customerRepository;
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
            _discountService = discountService;
        }

        public async Task<OrderDto> Handle(IReceiveContext<CreateOrderCommand> context, CancellationToken cancellationToken)
        {
            var command = context.Message;
            var customer = await _customerRepository.GetByIdAsync(command.CustomerId) ??
            throw new CustomerNotFoundException(command.CustomerId);

            var positions = new List<OrderPosition>();
            var readProducts = command.Positions.Select(async x => (await _productRepository.GetByIdAsync(x.ProductId)) ?? throw new ProductNotFoundException(x.ProductId)).ToList();
            var products = await Task.WhenAll(readProducts);
            foreach (var (product, position) in products.Zip(command.Positions))
            {
                positions.Add(new OrderPosition(product!, position.Quantity));
            }

            var order = customer.CreateOrder(positions);
            var discount = _discountService.FindTheBestDiscount(order);
            order.ApplyDiscount(discount);

            await _unitOfWork.SaveChangesAsync();
            return OrderDtoMapper.MapToOrderDto(order);
        }
    }
}
