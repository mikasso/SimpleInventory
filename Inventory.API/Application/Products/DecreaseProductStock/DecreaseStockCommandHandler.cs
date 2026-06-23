using Inventory.API.Application.Common.Exceptions;
using Inventory.Domain;
using Inventory.Domain.Products;
using Mediator.Net.Context;
using Mediator.Net.Contracts;

namespace Inventory.API.Application.Products.DecreaseProductStock
{
    public class DecreaseStockCommandHandler : ICommandHandler<DecreaseStockCommand>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DecreaseStockCommandHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(IReceiveContext<DecreaseStockCommand> context, CancellationToken cancellationToken)
        {
            var command = context.Message;
            var product = await _productRepository.GetByIdAsync(command.Id);
            if (product is null)
                throw new ProductNotFoundException(command.Id);
            product.DecreaseStock(command.Quantity);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
