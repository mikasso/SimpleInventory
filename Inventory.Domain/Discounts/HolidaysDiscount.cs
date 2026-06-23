using Inventory.Domain.Customers.Orders;

namespace Inventory.Domain.Discounts
{
    public class HolidaysDiscount : Discount
    {
        public DateTime HolidayDate { get; private set; }
        public decimal Percentage { get; private set; }

        public HolidaysDiscount(DateTime holidayDate, decimal percentage) : base(DiscountType.HolidaysSale)
        {
            Percentage = GuardPercentage(percentage);
            HolidayDate = holidayDate;
        }


        public override bool IsApplicable(Order order)
        {
            return HolidayDate.Date == order.CreatedAt.Date;
        }

        public override decimal Calculate(Order order)
        {
            if (order.Positions.Count == 0)
            {
                return 0;
            }

            var mostExpensiveProduct = order.Positions.MaxBy(x => x.Product.Price)!.Product;
            return mostExpensiveProduct.Price * Percentage / 100;
        }
    }
}
