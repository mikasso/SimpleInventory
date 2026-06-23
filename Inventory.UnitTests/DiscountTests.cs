using Inventory.Domain;
using Inventory.Domain.Customers;
using Inventory.Domain.Customers.Orders;
using Inventory.Domain.Discounts;
using Inventory.Domain.Products;

namespace Inventory.UnitTests
{
    public class DiscountTests
    {
        public Order GetOrder(int quantity1 = 1, int quantity2 = 1, DateTime? createdAt = null)
        {
            var pen = new Product("Pen", "Red Pen", 2, 100);
            var coffeCup = new Product("Coffe Cup", string.Empty, 4, 100);
            return new Order([new (pen, quantity1), new(coffeCup, quantity2)], Location.USA, createdAt);
        }


        [Fact]
        public void PercentageDiscount_ShouldCalculateDiscount()
        {
            var discount = new PercentageDiscountStub(10);
            var order = GetOrder();
            var result = discount.Calculate(order);

            Assert.Equal(5.4m, result);
        }

        [Fact]
        public void PercentageDiscount_ShouldThrow_WhenPercentageGreaterThan100()
        {
            var exception = Assert.Throws<InventoryDomainException>(() => new PercentageDiscountStub(101));

            Assert.Equal("Percentage Discount cannot be greater than 100 or be negative.", exception.Message);
        }

        [Fact]
        public void PercentageDiscount_ShouldThrow_WhenPercentageIsNegative()
        {
            var exception = Assert.Throws<InventoryDomainException>(() => new PercentageDiscountStub(-1));

            Assert.Equal("Percentage Discount cannot be greater than 100 or be negative.", exception.Message);
        }

        [Fact]
        public void NoneDiscount_ShouldReturnBaseValue()
        {
            var discount = new NoneDiscount();

            var order = GetOrder();
            var result = discount.Calculate(order);

            Assert.Equal(order.BaseValue, result);
        }

        [Fact]
        public void VolumeBasedDiscount_ShouldBeApplicable_WhenOrderHasEnoughPurchases()
        {
            var discount = new VolumeBasedDiscount(5, 10);
            var order = GetOrder(5, 5);

            var result = discount.IsApplicable(order);

            Assert.True(result, "The Discount was not applicable.");
        }

        [Fact]
        public void VolumeBasedDiscount_ShouldNotBeApplicable_WhenOrderHasEnoughPurchases()
        {
            var discount = new VolumeBasedDiscount(5, 10);
            var order = GetOrder(5, 1);

            var result = discount.IsApplicable(order);

            Assert.True(result, "The Discount was not applicable.");
        }

        [Fact]
        public void HolidaysDiscount_ShouldBeApplicable_WhenDateIsInHolidays()
        {
            var date = DateTime.Parse("01/01/2025 07:22:16");
            DateOnly[] holidays = [new DateOnly(2025, 1, 1)];

            var holidayDiscount = new HolidaysDiscount(holidays, 10); 
            var order = GetOrder(1, 1, date);

            var result = holidayDiscount.IsApplicable(order);

            Assert.True(result);
        }

        [Fact]
        public void HolidaysDiscount_ShouldDiscountOnlyTheMostExpensiveProduct()
        {
            var date = DateTime.Parse("01/01/2025 07:22:16");
            DateOnly[] holidays = [new DateOnly(2025, 1, 1)];

            var holidayDiscount = new HolidaysDiscount(holidays, 100);
            var order = GetOrder();

            var result = holidayDiscount.Calculate(order);

            Assert.Equal(result, 2);
        }

        [Fact]
        public void HolidaysDiscount_ShouldBeNotApplicable_WhenDateIsNotInHolidays()
        {
            var date = DateTime.Parse("02/01/2025 07:22:16");
            DateOnly[] holidays = [new DateOnly(2025, 1, 1)];

            var holidayDiscount = new HolidaysDiscount(holidays, 10);
            var coffeCup = new Product("Coffe Cup", string.Empty, 3.25m, 1);
            var order = new Order([new(coffeCup, 1)], Location.USA, date);

            var result = holidayDiscount.IsApplicable(order);
            Assert.False(result);
        }

    }
}
