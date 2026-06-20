using Inventory.Domain.Discounts;

namespace Inventory.Domain.Customers.Orders
{
    public class Order 
    {
        public Guid Id { get; private set; }

        private List<OrderPosition> _positions;
        public IReadOnlyList<OrderPosition> Positions { get => _positions.AsReadOnly(); }
        public decimal BaseValue { get; private set; }
        public Location OrderLocation { get; private set; }
        public decimal Value { get; private set; } 
        public Discount Discount { get; private set; }

        public Order(IEnumerable<OrderPosition> positions, Location orderLocation, Discount? discount = null)
        {
            Id = Guid.NewGuid();
            OrderLocation = orderLocation;
            _positions = new List<OrderPosition>();

            if(positions.Count() == 0)
            {
                throw new InventoryDomainException("Order cannot be created without any ordered products.");
            }

            foreach (var position in positions)
            {
                AddPosition(position);
            }
            Discount = discount ?? new NoneDiscount();
            CalculateOrderValue();
        }

        private void AddPosition(OrderPosition position)
        {
            _positions.Add(position);
            position.Product.DecreaseStock(position.Count);
        }

        private void CalculateOrderValue()
        {
            BaseValue = _positions.Sum(x => x.Count * x.Product.Price);
            Value = OrderValueCalculator.Calculate(this);
        }
    }
}
