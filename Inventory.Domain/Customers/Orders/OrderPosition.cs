using Inventory.Domain.Products;

namespace Inventory.Domain.Customers.Orders
{
    public class OrderPosition
    {
        public OrderPosition(Product product, int count)
        {
            Product = product;
            Count = count;
        }

        public Product Product { get; set; }

        public int Count { get; set; }
    }
}
