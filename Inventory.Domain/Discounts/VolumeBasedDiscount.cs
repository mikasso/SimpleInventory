using Inventory.Domain.Customers.Orders;

namespace Inventory.Domain.Discounts
{
    public class VolumeBasedDiscount(int purchasesThreshold, decimal percentage) : PercentageDiscount(DiscountType.VolumeBasedDiscount, percentage)
    {
        public int PurchasesThreshold { get; private set; } = purchasesThreshold;
        public override bool IsApplicable(Order order)
        {
            var purchases = order.Positions.Sum(x => x.Quantity);
            return (purchases >= purchasesThreshold);
        }
    }
}
