using Inventory.Domain;
using Inventory.Domain.Products;
using Mediator.Net.Context;
using Mediator.Net.Contracts;

namespace Inventory.API.Application.Products.CreateProduct
{
    public class CreateProductCommandHandler : ICommandHandler<CreateProductCommand, ProductDto>
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateProductCommandHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ProductDto> Handle(IReceiveContext<CreateProductCommand> context, CancellationToken cancellationToken)
        {
            var command = context.Message;
            var product = new Product(command.Name, command.Description, command.Price, command.Stock);
            await _productRepository.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();
            return ProductDtoMapper.Map(product);
        }
    }
}
