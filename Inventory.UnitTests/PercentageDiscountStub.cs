using Inventory.Domain.Customers.Orders;
using Inventory.Domain.Discounts;

namespace Inventory.UnitTests
{
    public class PercentageDiscountStub(decimal percentage) : PercentageDiscount(DiscountType.VolumeBasedDiscount, percentage)
    {
        public override bool IsApplicable(Order order) => true;
    }
}
