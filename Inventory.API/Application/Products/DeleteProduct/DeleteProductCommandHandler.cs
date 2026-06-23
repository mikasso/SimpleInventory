using Inventory.API.Application.Common.Exceptions;
using Inventory.Domain;
using Inventory.Domain.Products;
using Mediator.Net.Context;
using Mediator.Net.Contracts;

namespace Inventory.API.Application.Products.DeleteProduct
{
    public class DeleteProductCommandHandler : ICommandHandler<DeleteProductCommand>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteProductCommandHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(IReceiveContext<DeleteProductCommand> context, CancellationToken cancellationToken)
        {
            var command = context.Message;
            var product = await _productRepository.GetByIdAsync(command.Id);
            if (product is null)
                throw new ProductNotFoundException(command.Id);
            product.Delete();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
