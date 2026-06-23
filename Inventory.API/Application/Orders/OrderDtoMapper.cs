using Inventory.API.Application.Products;
using Inventory.Domain.Customers.Orders;
using Inventory.Infrastructure.ReadDatabase.Models;

namespace Inventory.API.Application.Orders
{
    internal static class OrderDtoMapper
    {
        public static OrderDto MapToOrderDto(Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                BaseValue = order.BaseValue,
                Value = order.Value,
                ExtraCosts = order.ExtraCosts,
                DiscountValue = order.DiscountValue,
                CreatedAt = order.CreatedAt,
                DiscountType = order.Discount.DiscountType,
                Positions = order.Positions.Select(p => new OrderPositionDto
                {
                    Product = ProductDtoMapper.Map(p.Product),
                    Quantity = p.Quantity,
                }).ToList()
            };
        }

        public static OrderDto MapToOrderDto(OrderReadModel order)
        {
            return new OrderDto
            {
                Id = order.Id,
                BaseValue = order.BaseValue,
                Value = order.Value,
                ExtraCosts = order.ExtraCosts,
                DiscountValue = order.DiscountValue,
                CreatedAt = order.CreatedAt,
                DiscountType = order.Discount.DiscountType,
                Positions = order.Positions.Select(p => new OrderPositionDto
                {
                    Product = ProductDtoMapper.Map(p.Product),
                    Quantity = p.Quantity,
                }).ToList()
            };
        }
    }
}