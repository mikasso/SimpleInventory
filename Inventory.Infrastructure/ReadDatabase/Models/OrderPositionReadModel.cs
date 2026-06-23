namespace Inventory.Infrastructure.ReadDatabase.Models
{
    public class OrderPositionReadModel
    {
        public Guid OrderId { get; set; }
        public Guid ProductId { get; set; }
        public int Quantity { get; set; }
        public OrderReadModel Order { get; set; }
        public ProductReadModel Product { get; set; }
    }
}
