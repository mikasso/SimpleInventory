namespace Inventory.Domain.Customers.Orders
{
    public static class ExtraCostsCalculator
    {
        private const decimal EuMultiplier = 0.15m;
        private const decimal AsiaMultiplier = 0.05m;

        public static decimal Calculate(Order order)
        {
            var discountedValue = order.BaseValue - order.DiscountValue;
            return order.OrderLocation switch
            {
                Location.USA => 0,
                Location.EU => discountedValue * EuMultiplier,
                Location.ASIA => discountedValue * AsiaMultiplier,
                _ => throw new ArgumentException(nameof(order.OrderLocation)),
            };
        }
    }
}
