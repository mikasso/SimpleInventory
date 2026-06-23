namespace Inventory.API.Application.Orders.CreateOrder
{
    public class CreateOrderRequest
    {
        public Guid CustomerId { get; set; }
        public List<OrderProductItem> Products { get; set; } = new();
    }

    public class OrderProductItem
    {
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
