using Inventory.Domain.SeedWork;

namespace Inventory.Domain.Products
{
    public class Product : Entity
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }

        public string Description { get; private set; }

        public decimal Price { get; private set; }

        public int Stock { get; private set; }

        public bool IsDeleted { get; private set; }

        public Product(string name, string description, decimal price, int stock)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new InventoryDomainException("Name cannot be empty.");

            if (price < 0)
                throw new InventoryDomainException("Price cannot be negative.");

            if (stock < 0)
                throw new InventoryDomainException("Stock cannot be negative.");


            Name = name;
            Description = description;
            Price = price;
            Stock = stock;
        }

        //EF constructor
        private Product() { }

        public void DecreaseStock(int quantity)
        {
            EnsureNotDeleted();

            if (quantity < 0)
                throw new InventoryDomainException(
                    "Cannot subtract negative quantity from stock.");

            if (Stock - quantity < 0)
                throw new InventoryDomainException(
                    $"Not enough {Name} in stock. Requested quantity: {quantity}, current stock: {Stock}");

            Stock -= quantity;
        }

        public void IncreaseStock(int quantity)
        {
            EnsureNotDeleted();
            if (quantity < 0)
            {
                throw new InventoryDomainException($"Cannot add negativen quantity to stock");
            }

            Stock = Stock + quantity;
        }

        public void UpdateDetails(string name, string description)
        {
            EnsureNotDeleted();
            if (string.IsNullOrWhiteSpace(name))
                throw new InventoryDomainException("Name cannot be empty.");

            Name = name;
            Description = description;
        }

        public void ChangePrice(decimal price)
        {
            EnsureNotDeleted();
            if (price < 0)
                throw new InventoryDomainException("Price cannot be negative.");

            Price = price;

            Raise(new ProductPriceChanged(Id));
        }


        public void Delete()
        {
            IsDeleted = true;
        }

        private void EnsureNotDeleted()
        {
            if (IsDeleted)
            {
                throw new InventoryDomainException(
                    $"Product '{Name}' has been deleted.");
            }
        }
    }
}
