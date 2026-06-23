namespace Inventory.API.Configs
{
    public class DiscountConfig
    {
        public List<VolumeDiscountItem> VolumeDiscounts { get; init; } = [];
        public List<DateOnly> HolidaysDates { get; init; } = [];
        public decimal HolidaysDiscountPercentage { get; init; }
        public DateOnly BlackFridayDate { get; init; }
        public decimal BlackFridayDiscountPercentage { get; init; }
    }

    public class VolumeDiscountItem
    {
        public int PurchasesThreshold { get; init; }
        public decimal Percentage { get; init; }
    }
}
