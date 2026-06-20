using Inventory.Domain.Customers.Orders;

namespace Inventory.Domain.Discounts
{
    public class NoneDiscount() : Discount("None")
    {
        public override decimal Calculate(decimal value) => value;

        public override bool IsApplicable(Order order) => true;
    }
}
