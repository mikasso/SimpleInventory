using Inventory.Domain.Customers.Orders;

namespace Inventory.Domain.Discounts
{
    public class VolumeBasedDiscount(string name, int purchasesThreshold, decimal percentage) : PercentageDiscount(name, percentage)
    {
        public override bool IsApplicable(Order order)
        {
            var purchases = order.Positions.Sum(x => x.Count);
            return (purchases >= purchasesThreshold);
        }
    }
}
