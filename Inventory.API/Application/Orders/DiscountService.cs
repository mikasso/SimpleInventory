using Inventory.Domain.Customers.Orders;
using Inventory.Domain.Discounts;

namespace Inventory.API.Application.Orders
{
    public class DiscountService : IDiscountService
    {
        private readonly IReadOnlyList<Discount> _activeDiscounts;

        public DiscountService(IEnumerable<Discount> activeDiscounts) {
            _activeDiscounts = activeDiscounts.ToList().AsReadOnly();
        }

        public Discount FindTheBestDiscount(Order order)
        {
            if (_activeDiscounts.Count == 0)
            {
                return new NoneDiscount();
            }


            var applicableDiscounts = _activeDiscounts.Where(x => x.IsApplicable(order)).ToList();
            if(applicableDiscounts.Count == 0)
            {
                return new NoneDiscount();
            }

            var result = applicableDiscounts.MinBy(x => x.Calculate(order));

            return result;
        }
    }
}
