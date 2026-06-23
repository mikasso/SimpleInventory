namespace Inventory.Domain.Customers.Orders
{
    public static class OrderValueCalculator
    {
        public static decimal EuMultiplier = 1.15m;
        public static decimal AsiaMultiplier = 1.05m;

        public static decimal CalculateLocationValue(decimal baseValue, Location customerLocation) => customerLocation switch
        {
            Location.USA => baseValue,
            Location.EU => baseValue * EuMultiplier,
            Location.ASIA => baseValue * AsiaMultiplier,
            _ => throw new ArgumentException(nameof(customerLocation)),
        };

        public static decimal Calculate(Order order)
        {
            var discountedValue = order.Discount.Calculate(order);
            var finalValue = CalculateLocationValue(discountedValue, order.OrderLocation);
            return finalValue;
        }
    }
}
