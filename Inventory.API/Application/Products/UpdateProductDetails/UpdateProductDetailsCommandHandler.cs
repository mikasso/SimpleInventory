using Inventory.API.Application.Common.Exceptions;
using Inventory.Domain;
using Inventory.Domain.Products;
using Mediator.Net.Context;
using Mediator.Net.Contracts;

namespace Inventory.API.Application.Products.UpdateProductDetails
{
    public class UpdateProductDetailsCommandHandler : ICommandHandler<UpdateProductDetailsCommand>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateProductDetailsCommandHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task Handle(IReceiveContext<UpdateProductDetailsCommand> context, CancellationToken cancellationToken)
        {
            var command = context.Message;
            var product = await _productRepository.GetByIdAsync(command.Id);
            if (product is null)
                throw new ProductNotFoundException(command.Id);
            product.UpdateDetails(command.Name, command.Description);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}