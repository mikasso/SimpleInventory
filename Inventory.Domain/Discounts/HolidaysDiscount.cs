using Inventory.Domain.Customers.Orders;

namespace Inventory.Domain.Discounts
{
    public class HolidaysDiscount : Discount
    {
        private readonly PercentageValue _percentage;
        private readonly List<DateTime> _holidayDateTimes;

        public HolidaysDiscount(IEnumerable<DateOnly> holidayDates, decimal percentage) : base(DiscountType.HolidaysSale)
        {
            _percentage = (PercentageValue) percentage;
            _holidayDateTimes = holidayDates.Select(x => x.ToDateTime(new TimeOnly(0))).ToList();
        }

        public override bool IsApplicable(Order order)
        {
            return _holidayDateTimes.Any(x => x == order.CreatedAt.Date);
        }

        public override decimal Calculate(Order order)
        {
            if(order.Positions.Count == 0)
            {
                return 0;
            }

            var discountedProduct = order.Positions.MaxBy(x => x.Product.Price)!;
            var discountProductPrice = discountedProduct.Product.Price * (1 - _percentage / 100);
            return order.BaseValue - discountedProduct.Product.Price + discountProductPrice;
        }
    }
}
