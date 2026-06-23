using Inventory.Domain.Customers;
using Inventory.Domain.Discounts;

namespace Inventory.Infrastructure.ReadDatabase.Models
{
    public class OrderReadModel
    {
        public Guid Id { get; set; }
        public decimal BaseValue { get; set; }
        public decimal ExtraCosts { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal Value { get => BaseValue + ExtraCosts - DiscountValue; }
        public Discount Discount { get; set; }
        public DateTime CreatedAt { get; set; }
        public Location OrderLocation { get; set; }
        public Guid CustomerId { get; set; }
        public ICollection<OrderPositionReadModel> Positions { get; set; } = new List<OrderPositionReadModel>();
    }
}
