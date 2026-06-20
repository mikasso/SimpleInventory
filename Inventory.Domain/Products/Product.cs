namespace Inventory.Domain.Products
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Name { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; }

        public int Stock { get; set; }

        public Product(string name, string description, decimal price, int stock)
        {
            Id = Guid.NewGuid();
            Name = name;
            Description = description;
            Price = price;
            Stock = stock;
        }

        //EF constructor
        private Product() {}

        internal void DecreaseStock(int Quantity)
        {
            if (Stock - Quantity < 0)
            {
                throw new InventoryDomainException($"Not enough {Name} in stock. Requested quantity: {Quantity}, current stock: {Stock}");
            }

            Stock = Stock - Quantity;
        }
    }
}
