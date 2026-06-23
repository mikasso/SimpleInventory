using Inventory.API.Application.Products;
using Inventory.Domain.Discounts;
using Mediator.Net.Contracts;

namespace Inventory.API.Application.Orders
{
    public class OrderDto : IResponse
    {
        public Guid Id { get; set; }
        public decimal BaseValue { get; set; }
        public decimal DiscountValue { get; set; }
        public decimal ExtraCosts { get; set; }
        public decimal Value { get; set; }
        public DiscountType DiscountType { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<OrderPositionDto> Positions { get; set; } = new();
    }

    public class OrderPositionDto
    {
        public ProductDto Product { get; set; }
        public int Quantity { get; set; }
    }
}
