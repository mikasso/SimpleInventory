using Inventory.Domain.Customers.Orders;

namespace Inventory.Domain.Discounts
{
    public class BlackFridayDiscount(DateOnly blackFridayDate, decimal percentage) : PercentageDiscount(DiscountType.BlackFridaySale, percentage)
    {
        private readonly DateTime _blackFridayDateTime = blackFridayDate.ToDateTime(new TimeOnly(0));
        public override bool IsApplicable(Order order)
        {
            return _blackFridayDateTime == order.CreatedAt.Date;
        }
    }
}
