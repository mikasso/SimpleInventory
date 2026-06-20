using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Domain.Discounts
{
    public interface IDiscountService
    {
        Discount FindTheBestDiscount(OrderDiscountInfo orderInfo);
    }

    public record OrderDiscountInfo(int Purchases, DateTime CreationDate);
}
