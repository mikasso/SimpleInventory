using Inventory.Domain.Customers.Orders;

namespace Inventory.Domain.Discounts
{
    public abstract class PercentageDiscount : Discount
    {
        public decimal Percentage { get; private set; }

        public PercentageDiscount(DiscountType discountType, decimal percentage) : base(discountType)
        {
            Percentage = GuardPercentage(percentage);
        }

        public override decimal Calculate(Order order) { 
            return  order.BaseValue * Percentage / 100;
        }
    }
}
