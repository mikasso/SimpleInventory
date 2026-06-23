using Inventory.Domain.Customers.Orders;
using System.Text.Json.Serialization;

namespace Inventory.Domain.Discounts
{
    public class HolidaysDiscount : Discount
    {
        public DateTime HolidayDate { get; private set; }
        public decimal Percentage { get; private set; }

        [JsonConstructor]
        public HolidaysDiscount(DateTime holidayDate, decimal percentage) : base(DiscountType.HolidaysSale)
        {
            Percentage = (PercentageValue) percentage;
            HolidayDate = holidayDate;
        }


        public override bool IsApplicable(Order order)
        {
            return HolidayDate.Date == order.CreatedAt.Date;
        }

        public override decimal Calculate(Order order)
        {
            if(order.Positions.Count == 0)
            {
                return 0;
            }

            var discountedProduct = order.Positions.MaxBy(x => x.Product.Price)!;
            var discountProductPrice = discountedProduct.Product.Price * (1 - Percentage / 100);
            return order.BaseValue - discountedProduct.Product.Price + discountProductPrice;
        }
    }
}
