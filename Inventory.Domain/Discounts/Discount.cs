using Inventory.Domain.Customers.Orders;

namespace Inventory.Domain.Discounts
{
    public abstract class Discount(string name) 
    {
        public abstract bool IsApplicable(Order order);
        public abstract decimal Calculate(decimal value);
        public string Name { get; } = name;
    }
}
