using Inventory.API.Application.Orders;
using Inventory.API.Application.Orders.CreateOrder;
using Inventory.API.Application.Orders.GetOrderById;
using Inventory.API.Application.Products;
using Inventory.API.Application.Products.GetProductById;
using Mediator.Net;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public OrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDto>> GetOrderById(Guid id)
        {
            var order = await _mediator.RequestAsync<GetOrderByIdQuery, OrderDto>(new GetOrderByIdQuery(id));

            return Ok(order);
        }

        [HttpPost]
        public async Task<ActionResult<OrderDto>> CreateOrder([FromBody] CreateOrderRequest request)
        {
            var command = new CreateOrderCommand(request.CustomerId, request.Products);
            var order = await _mediator.SendAsync<CreateOrderCommand, OrderDto>(command);

            return CreatedAtAction(nameof(GetOrderById), new { id = order.Id }, order);
        }
    }
}