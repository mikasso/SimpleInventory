using Inventory.API.Application.Orders;
using Inventory.API.Application.Products;
using Inventory.API.Application.Products.ChangeProductPrice;
using Inventory.API.Application.Products.CreateProduct;
using Inventory.API.Application.Products.DecreaseProductStock;
using Inventory.API.Application.Products.GetAllProducts;
using Inventory.API.Application.Products.GetProductById;
using Inventory.API.Application.Products.IncreaseProductStock;
using Inventory.API.Application.Products.DeleteProduct;
using Inventory.API.Application.Products.UpdateProductDetails;
using Inventory.API.DTOs;
using Mediator.Net;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ProductsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
        {
            var result = await _mediator.RequestAsync<GetAllProductsQuery, ProductList>(new GetAllProductsQuery());

            return Ok(result.Products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDto>> GetProductById(Guid id)
        {
            var product = await _mediator.RequestAsync<GetProductByIdQuery, ProductDto>(new GetProductByIdQuery(id));

            return Ok(product);
        }
        [HttpPost]
        public async Task<ActionResult<ProductDto>> CreateProduct([FromBody] CreateProductRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var command = new CreateProductCommand(request.Name, request.Description, request.Price, request.Stock);
            var product = await _mediator.SendAsync<CreateProductCommand, ProductDto>(command);

            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
        }

        [HttpPatch("{id}/price")]
        public async Task<ActionResult> ChangePrice(
            Guid id,
            ChangeProductPriceRequest request)
        {
            var command = new ChangeProductPriceCommand(id, request.newPrice);
            await _mediator.SendAsync(command);
            return NoContent();
        }

        [HttpPatch("{id}")]
        public async Task<ActionResult> UpdateDetails(
            Guid id,
            UpdateProductDetailsRequest request)
        {
            var command = new UpdateProductDetailsCommand(id, request.name, request.description);
            await _mediator.SendAsync(command);
            return NoContent();
        }


        [HttpPost("{id}/stock-increments")]
        public async Task<ActionResult> IncreaseStock(
            Guid id,
            IncreaseStockRequest request)
        {
            var command = new IncreaseStockCommand(id, request.quantity);
            await _mediator.SendAsync(command);
            return NoContent();
        }

        [HttpPost("{id}/stock-decrements")]
        public async Task<ActionResult> DecreaseStock(
            Guid id,
            DecreaseStockRequest request)
        {
            var command = new DecreaseStockCommand(id, request.quantity);
            await _mediator.SendAsync(command);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var command = new DeleteProductCommand(id);
            await _mediator.SendAsync(command);
            return NoContent();
        }
    }
}
