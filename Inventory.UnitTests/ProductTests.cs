using Inventory.Domain;
using Inventory.Domain.Products;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.UnitTests
{
    public class ProductTests
    {
        [Fact]
        public void Constructor_Should_Create_Product()
        {
            var product = new Product(
                "Laptop",
                "Gaming laptop",
                1500m,
                10);

            Assert.Equal("Laptop", product.Name);
            Assert.Equal("Gaming laptop", product.Description);
            Assert.Equal(1500m, product.Price);
            Assert.Equal(10, product.Stock);
            Assert.False(product.IsDeleted);
        }

        [Fact]
        public void Constructor_Should_Throw_When_Name_Is_Empty()
        {
            Assert.Throws<InventoryDomainException>(() =>
                new Product("", "desc", 100m, 5));
        }

        [Fact]
        public void Constructor_Should_Throw_When_Price_Is_Negative()
        {
            Assert.Throws<InventoryDomainException>(() =>
                new Product("Laptop", "desc", -1m, 5));
        }

        [Fact]
        public void Constructor_Should_Throw_When_Stock_Is_Negative()
        {
            Assert.Throws<InventoryDomainException>(() =>
                new Product("Laptop", "desc", 100m, -1));
        }

        [Fact]
        public void IncreaseStock_Should_Increase_Stock()
        {
            var product = new Product("Laptop", "desc", 100m, 10);

            product.IncreaseStock(5);

            Assert.Equal(15, product.Stock);
        }

        [Fact]
        public void IncreaseStock_Should_Throw_When_Quantity_Is_Negative()
        {
            var product = new Product("Laptop", "desc", 100m, 10);

            Assert.Throws<InventoryDomainException>(() =>
                product.IncreaseStock(-5));
        }

        [Fact]
        public void DecreaseStock_Should_Decrease_Stock()
        {
            var product = new Product("Laptop", "desc", 100m, 10);

            product.DecreaseStock(4);

            Assert.Equal(6, product.Stock);
        }

        [Fact]
        public void DecreaseStock_Should_Throw_When_Quantity_Is_Negative()
        {
            var product = new Product("Laptop", "desc", 100m, 10);

            Assert.Throws<InventoryDomainException>(() =>
                product.DecreaseStock(-1));
        }

        [Fact]
        public void DecreaseStock_Should_Throw_When_There_Is_Not_Enough_Stock()
        {
            var product = new Product("Laptop", "desc", 100m, 10);

            Assert.Throws<InventoryDomainException>(() =>
                product.DecreaseStock(20));

            Assert.Equal(10, product.Stock);
        }

        [Fact]
        public void ChangePrice_Should_Change_Price()
        {
            var product = new Product("Laptop", "desc", 100m, 10);

            product.ChangePrice(150m);

            Assert.Equal(150m, product.Price);
        }

        [Fact]
        public void ChangePrice_Should_Throw_When_Price_Is_Negative()
        {
            var product = new Product("Laptop", "desc", 100m, 10);

            Assert.Throws<InventoryDomainException>(() =>
                product.ChangePrice(-1m));
        }

        [Fact]
        public void UpdateDetails_Should_Update_Name_And_Description()
        {
            var product = new Product("Laptop", "Old description", 100m, 10);

            product.UpdateDetails("Desktop", "New description");

            Assert.Equal("Desktop", product.Name);
            Assert.Equal("New description", product.Description);
        }

        [Fact]
        public void Delete_Should_Mark_Product_As_Deleted()
        {
            var product = new Product("Laptop", "desc", 100m, 10);

            product.Delete();

            Assert.True(product.IsDeleted);
        }

        [Fact]
        public void Deleted_Product_Should_Not_Allow_Changing_Price()
        {
            var product = new Product("Laptop", "desc", 100m, 10);

            product.Delete();

            Assert.Throws<InventoryDomainException>(() =>
                product.ChangePrice(200m));
        }

        [Fact]
        public void Deleted_Product_Should_Not_Allow_Increasing_Stock()
        {
            var product = new Product("Laptop", "desc", 100m, 10);

            product.Delete();

            Assert.Throws<InventoryDomainException>(() =>
                product.IncreaseStock(5));
        }

        [Fact]
        public void Deleted_Product_Should_Not_Allow_Decreasing_Stock()
        {
            var product = new Product("Laptop", "desc", 100m, 10);

            product.Delete();

            Assert.Throws<InventoryDomainException>(() =>
                product.DecreaseStock(1));
        }

        [Fact]
        public void Deleted_Product_Should_Not_Allow_Updating_Details()
        {
            var product = new Product("Laptop", "desc", 100m, 10);

            product.Delete();

            Assert.Throws<InventoryDomainException>(() =>
                product.UpdateDetails("Desktop", "new"));
        }
    }
}
