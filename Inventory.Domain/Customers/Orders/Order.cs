using Inventory.Domain.Discounts;
using Inventory.Domain.SeedWork;

namespace Inventory.Domain.Customers.Orders
{
    public class Order : Entity
    {
        public Guid Id { get; private set; }
        public ICollection<OrderPosition> Positions { get; private set; }
        public decimal BaseValue { get; private set; }
        public decimal ExtraCosts { get; private set; }
        public decimal DiscountValue { get; private set; }
        public decimal Value { get => BaseValue + ExtraCosts - DiscountValue; }
        public Location OrderLocation { get; private set; }
        public Discount Discount { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public Order(List<OrderPosition> positions, Location orderLocation, DateTime? dateTime = null)
        {
            OrderLocation = orderLocation;
            Positions = new List<OrderPosition>();

            if (positions.Count() == 0)
            {
                throw new InventoryDomainException("Order cannot be created without any ordered products.");
            }

            foreach (var position in positions)
            {
                AddPosition(position);
            }
            CreatedAt = dateTime ?? DateTime.UtcNow;
            Discount = new NoneDiscount();
            CalculateOrderValue();
        }

        private Order() { Positions = new List<OrderPosition>(); }
        
        public void ApplyDiscount(Discount discount)
        {
            Discount = discount;
            CalculateOrderValue();
        }
        private void AddPosition(OrderPosition position)
        {
            Positions.Add(position);
            position.Product.DecreaseStock(position.Quantity);
        }

        public void CalculateOrderValue()
        {
            BaseValue = Positions.Sum(x => x.Quantity * x.Product.Price);
            DiscountValue = Discount.Calculate(this);
            ExtraCosts = ExtraCostsCalculator.Calculate(this);
        }
    }
}
