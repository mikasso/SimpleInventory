using Inventory.Domain.Customers.Orders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Domain.Discounts
{
    public interface IDiscountService
    {
        Discount FindTheBestDiscount(Order order);
    }

}
