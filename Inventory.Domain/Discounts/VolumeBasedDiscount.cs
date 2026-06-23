using Inventory.Domain.Customers.Orders;

namespace Inventory.Domain.Discounts
{
    public class VolumeBasedDiscount(int purchasesThreshold, decimal percentage) : PercentageDiscount(DiscountType.VolumeBasedDiscount, percentage)
    {
        public override bool IsApplicable(Order order)
        {
            var purchases = order.Positions.Sum(x => x.Quantity);
            return (purchases >= purchasesThreshold);
        }
    }
}
