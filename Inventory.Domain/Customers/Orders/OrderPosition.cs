using Inventory.Domain.Products;

namespace Inventory.Domain.Customers.Orders
{
    public class OrderPosition
    {
        public OrderPosition(Product product, int quantity)
        {
            Product = product;
            Quantity = quantity;
        }

        private OrderPosition() { }

        public Product Product { get; private set; }
        public int Quantity { get; private set; }
    }
}
