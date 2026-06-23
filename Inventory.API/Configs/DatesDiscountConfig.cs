namespace Inventory.API.Configs
{
    public class DatesDiscountConfig
    {
        public List<DateOnly> HolidaysDates { get; init; } = [];

        public DateOnly BlackFridayDate { get; init; }
    }
}
