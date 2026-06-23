using Inventory.Domain.Customers.Orders;

namespace Inventory.Domain.Discounts
{
    public abstract class PercentageDiscount(DiscountType discountType, decimal percentage) : Discount(discountType)
    {
        public decimal Percentage { get; private set; } = percentage;
        private readonly PercentageValue _percentage = (PercentageValue)percentage;

        public override decimal Calculate(Order order) { 
            return  order.BaseValue * (1 - _percentage / 100);
        }
    }
}
