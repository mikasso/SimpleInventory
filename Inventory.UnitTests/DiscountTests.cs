using Inventory.Domain;
using Inventory.Domain.Customers;
using Inventory.Domain.Customers.Orders;
using Inventory.Domain.Discounts;
using Inventory.Domain.Products;

namespace Inventory.UnitTests
{
    public class DiscountTests
    {

        [Fact]
        public void PercentageDiscount_ShouldCalculateDiscount()
        {
            var discount = new PercentageDiscountStub(10);

            var result = discount.Calculate(200);

            Assert.Equal(180, result);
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
        public void NoneDiscount_ShouldReturnInputValue()
        {
            var discount = new NoneDiscount();

            var result = discount.Calculate(200);

            Assert.Equal(200, result);
        }

        [Fact]
        public void VolumeBasedDiscount_ShouldBeApplicable_WhenOrderHasEnoughPurchases()
        {
            var discount = new VolumeBasedDiscount("test", 5, 10);
            var pen = new Product("Pen", "Red Pen", 1.25m, 100);
            var coffeCup = new Product("Coffe Cup", string.Empty, 3.25m, 1);
            var order = new Order([new(pen, 4), new(coffeCup, 1)], Location.USA);

            var result = discount.IsApplicable(order);

            Assert.True(result, "The Discount was not applicable.");
        }

        [Fact]
        public void VolumeBasedDiscount_ShouldNotBeApplicable_WhenOrderHasEnoughPurchases()
        {
            var discount = new VolumeBasedDiscount("test", 5, 10);
            var coffeCup = new Product("Coffe Cup", string.Empty, 3.25m, 1);
            var order = new Order([new(coffeCup, 1)], Location.USA);

            var result = discount.IsApplicable(order);

            Assert.False(result, "The Discount was applicable.");
        }

        [Fact]
        public void TimeBasedDiscount_ShouldBeApplicable_WhenOrderCreatedWithinRangeTime()
        {
            var discount = new TimeBasedDiscount("test", DateTime.Now.AddDays(-0.5), DateTime.Now.AddDays(0.5), 10);
            var coffeCup = new Product("Coffe Cup", string.Empty, 3.25m, 1);
            var order = new Order([new(coffeCup, 1)], Location.USA);

            var result = discount.IsApplicable(order);

            Assert.True(result, "The Discount was not applicable.");
        }

        [Fact]
        public void TimeBasedDiscount_ShouldNotBeApplicable_WhenOrderCreatedAfterRangeTime()
        {
            var discount = new TimeBasedDiscount("test", DateTime.Now.AddDays(-2), DateTime.Now.AddDays(-1), 10);
            var coffeCup = new Product("Coffe Cup", string.Empty, 3.25m, 1);
            var order = new Order([new(coffeCup, 1)], Location.USA);

            var result = discount.IsApplicable(order);

            Assert.False(result, "The Discount was applicable.");
        }

        [Fact]
        public void TimeBasedDiscount_ShouldNotBeApplicable_WhenOrderCreatedBeforeRangeTime()
        {
            var discount = new TimeBasedDiscount("test", DateTime.Now.AddDays(1), DateTime.Now.AddDays(2), 10);
            var coffeCup = new Product("Coffe Cup", string.Empty, 3.25m, 1);
            var order = new Order([new(coffeCup, 1)], Location.USA);

            var result = discount.IsApplicable(order);

            Assert.False(result, "The Discount was applicable.");
        }
    }
}
