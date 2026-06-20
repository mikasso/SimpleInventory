using Inventory.Domain.Customers.Orders;

namespace Inventory.Domain.Discounts
{
    public class TimeBasedDiscount(string name, DateTime start, DateTime end, decimal percentage) : PercentageDiscount(name, percentage)
    {
        public override bool IsApplicable(Order order)
        {
            return start < order.CreatedAt && order.CreatedAt < end;
        }
    }
}
