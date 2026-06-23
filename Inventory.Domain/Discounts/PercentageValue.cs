namespace Inventory.Domain.Discounts
{
    internal struct PercentageValue
    {
        private decimal _value;
        private PercentageValue(decimal percentage)
        {
            _value = (percentage > 100 || percentage < 0) ?
            throw new InventoryDomainException("Percentage Discount cannot be greater than 100 or be negative.")
            : percentage;
        }

        public static explicit operator PercentageValue(decimal value)
        {
            return new PercentageValue(value);
        }

        public static implicit operator decimal(PercentageValue packed)
        {
            return packed._value;
        }
    }
}
