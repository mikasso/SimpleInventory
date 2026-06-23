using Inventory.API.Application.Orders;
using Inventory.Domain.Customers;
using Inventory.Domain.Customers.Orders;
using Inventory.Domain.Discounts;
using Inventory.Domain.Products;

namespace Inventory.UnitTests
{
    public class DiscountServiceTests
    {
        private static Order CreateOrder(int quantity = 1, decimal price = 100)
        {
            var product = new Product("Test", "Test", price, 100);
            return new Order([new(product, quantity)], Location.USA);
        }

        [Fact]
        public void FindTheBestDiscount_NoDiscountsRegistered_ReturnsNoneDiscount()
        {
            var service = new DiscountService([]);
            var order = CreateOrder();

            var result = service.FindTheBestDiscount(order);

            Assert.IsType<NoneDiscount>(result);
        }

        [Fact]
        public void FindTheBestDiscount_NoApplicableDiscounts_ReturnsNoneDiscount()
        {
            var discount = new VolumeBasedDiscount(100, 10);
            var service = new DiscountService([discount]);
            var order = CreateOrder(1);

            var result = service.FindTheBestDiscount(order);

            Assert.IsType<NoneDiscount>(result);
        }

        [Fact]
        public void FindTheBestDiscount_SingleApplicableDiscount_ReturnsThatDiscount()
        {
            var discount = new VolumeBasedDiscount(1, 10);
            var service = new DiscountService([discount]);
            var order = CreateOrder(5);

            var result = service.FindTheBestDiscount(order);

            Assert.Same(discount, result);
        }

        [Fact]
        public void FindTheBestDiscount_MultipleApplicable_ReturnsDiscountWithHighestValue()
        {
            var lowDiscount = new VolumeBasedDiscount(1, 10);
            var highDiscount = new VolumeBasedDiscount(1, 20);
            var service = new DiscountService([lowDiscount, highDiscount]);
            var order = CreateOrder(5, 100);

            var result = service.FindTheBestDiscount(order);

            Assert.Same(highDiscount, result);
            Assert.Equal(100, result.Calculate(order));
        }

        [Fact]
        public void FindTheBestDiscount_MaxByOverMinBy_DoesNotPickSmallest()
        {
            var tenPercent = new VolumeBasedDiscount(1, 10);
            var fivePercent = new VolumeBasedDiscount(1, 5);
            var service = new DiscountService([fivePercent, tenPercent]);
            var order = CreateOrder(5, 100);

            var result = service.FindTheBestDiscount(order);

            Assert.Same(tenPercent, result);
            Assert.Equal(50, result.Calculate(order));
        }
    }
}
