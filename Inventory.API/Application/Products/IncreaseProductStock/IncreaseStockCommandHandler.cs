using Inventory.API.Application.Common.Exceptions;
using Inventory.Domain;
using Inventory.Domain.Products;
using Mediator.Net.Context;
using Mediator.Net.Contracts;

namespace Inventory.API.Application.Products.IncreaseProductStock
{
    public class IncreaseStockCommandHandler : ICommandHandler<IncreaseStockCommand>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public IncreaseStockCommandHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(IReceiveContext<IncreaseStockCommand> context, CancellationToken cancellationToken)
        {
            var command = context.Message;
            var product = await _productRepository.GetByIdAsync(command.Id);
            if (product is null)
                throw new ProductNotFoundException(command.Id);
            product.IncreaseStock(command.Quantity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
