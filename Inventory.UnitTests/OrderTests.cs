using Inventory.Domain;
using Inventory.Domain.Customers;
using Inventory.Domain.Customers.Orders;
using Inventory.Domain.Products;

namespace Inventory.UnitTests
{
    public class OrderTests
    {
        [Fact]
        public void CreatingOrder_ShouldDecreaseEveryProductStock()
        {
            var pen = new Product("Pen", "Red Pen", 1.25m, 100);
            var coffeCup = new Product("Coffe Cup", string.Empty, 3.25m, 1);

            var order = new Order([new(pen, 2), new (coffeCup, 1)], Location.USA);

            Assert.Equal(98, pen.Stock);
            Assert.Equal(0, coffeCup.Stock);
        }

        [Fact]
        public void CreatingOrder_ShouldThrowException_WhenOrderedMoreThanInStock()
        {
            var product = new Product("Pen", "Red Pen", 1.25m, 1);

            var exception =  Assert.Throws<InventoryDomainException>(() => new Order([new(product, 2)], Location.USA));

            Assert.Equal("Not enough Pen in stock. Requested quantity: 2, current stock: 1", exception.Message);
        }

        [Fact]
        public void CreatingOrder_ShouldThrowException_WhenNoProductWasOrdered()
        {
            var exception = Assert.Throws<InventoryDomainException>(() => new Order([], Location.USA));

            Assert.Equal("Order cannot be created without any ordered products.", exception.Message);
        }


        [Fact]
        public void OrderBaseValue_ShouldEqualToSumOfAllProducts()
        {
            var pen = new Product("Pen", "Red Pen", 1.25m, 100);
            var headphones = new Product("Headphones", "Cool headphones!", 12, 100);

            var order = new Order([new(pen, 2), new (headphones, 4)], Location.USA);

            Assert.Equal(50.5m, order.BaseValue);
        }


        [Fact]
        public void OrderValue_ShouldBeEqualToBaseValue_ForUSACustomer()
        {
            var product = new Product("Pen", "Red Pen", 1.25m, 100);

            var order = new Order([new(product, 2)], Location.USA);

            Assert.Equal(order.BaseValue, order.Value);
        }

        [Fact]
        public void OrderValue_ShouldBeGreaterThanBaseValue_ForEUCustomer()
        {
            var product = new Product("Pen", "Red Pen", 1.25m, 100);

            var order = new Order([new(product, 2)], Location.EU);

            Assert.True( order.Value > order.BaseValue, "The Order Value was not greater than Base Value, but EU should have increased price");
        }

        [Fact]
        public void OrderValue_ShouldBeGreaterThanBaseValue_ForAsiaCustomer()
        {
            var product = new Product("Pen", "Red Pen", 1.25m, 100);

            var order = new Order([new(product, 2)], Location.ASIA);

            Assert.True(order.Value > order.BaseValue, "The Order Value was not greater than Base Value, but Asia should have increased price");
        }

        [Fact]
        public void OrderValue_ShouldBeLessThanBaseValue_ForUSACustomerWithDiscount()
        {
            var product = new Product("Ball", string.Empty, 10m, 100);

            var order = new Order([new(product, 1)], Location.USA);
            order.ApplyDiscount(new PercentageDiscountStub(10));

            Assert.True(order.Value < order.BaseValue, "The Order Value was not less than Base Value after discounting");
        }

        [Fact]
        public void OrderValue_ShouldBeCorrectlyCalculated_ForEuCustomerWithDiscount()
        {
            var product = new Product("Ball", string.Empty, 100m, 100);

            var order = new Order([new(product, 1)], Location.EU);
            order.ApplyDiscount(new PercentageDiscountStub(10));

            Assert.Equal(103.5m, order.Value);
        }
    }
}
