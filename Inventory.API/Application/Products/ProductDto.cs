using Mediator.Net.Contracts;

namespace Inventory.API.Application.Products
{
    public class ProductDto : IResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal UnitPrice { get; set; }
        public int Stock { get; set; }
    }
}
