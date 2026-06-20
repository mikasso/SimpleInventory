namespace Inventory.Domain.Discounts
{
    public abstract class PercentageDiscount(string name, decimal percentage) : Discount(name)
    {
        public decimal Percentage { get; } = (percentage > 100 || percentage < 0) ?
            throw new InventoryDomainException("Percentage Discount cannot be greater than 100 or be negative.") 
            : percentage;

        public override decimal Calculate(decimal value) { 
            return  value * (1 - Percentage / 100);
        }
    }
}
