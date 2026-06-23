using Inventory.Domain.Customers.Orders;

namespace Inventory.Domain.Discounts
{
    public class NoneDiscount() : Discount(DiscountType.None)
    {
        public override decimal Calculate(Order order) => 0;

        public override bool IsApplicable(Order order) => true;
    }
}
