using Inventory.Domain.Customers.Orders;
using System.Text.Json.Serialization;

namespace Inventory.Domain.Discounts
{
    [JsonDerivedType(typeof(NoneDiscount), typeDiscriminator: "none")]
    [JsonDerivedType(typeof(BlackFridayDiscount), typeDiscriminator: "blackFriday")]
    [JsonDerivedType(typeof(HolidaysDiscount), typeDiscriminator: "holidays")]
    [JsonDerivedType(typeof(VolumeBasedDiscount), typeDiscriminator: "volumeBased")]
    public abstract class Discount(DiscountType type) 
    {
        public abstract bool IsApplicable(Order order);
        public abstract decimal Calculate(Order order);
        public DiscountType DiscountType { get; } = type;

        protected static decimal GuardPercentage(decimal percentage)
        {
            if (percentage > 100 || percentage < 0)
                throw new InventoryDomainException("Percentage Discount cannot be greater than 100 or be negative.");
            return percentage;
        }
    }
}
