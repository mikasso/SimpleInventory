using Inventory.Domain.Customers.Orders;
using Inventory.Domain.Discounts;

namespace Inventory.UnitTests
{
    public class PercentageDiscountStub(decimal percentage) : PercentageDiscount("test", percentage)
    {
        public override bool IsApplicable(Order order) => true;
    }
}
