using Inventory.Domain.Customers.Orders;

namespace Inventory.Domain.Discounts
{
    public class BlackFridayDiscount(DateTime blackFridayDate, decimal percentage) : PercentageDiscount(DiscountType.BlackFridaySale, percentage)
    {
        public DateTime BlackFridayDate { get; private set; } = blackFridayDate;
        public override bool IsApplicable(Order order)
        {
            return BlackFridayDate.Date == order.CreatedAt.Date;
        }
    }
}
