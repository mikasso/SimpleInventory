using Inventory.Domain.Customers.Orders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Inventory.Domain.Customers
{
    public class Customer
    {
        public Guid Id { get; private set; }

        public string FullName { get; private set; }

        public Location Location { get; private set; }

        public List<Order> Orders { get; private set; } = new List<Order>();

        public Customer(string fullName, Location location)
        {
            Id = Guid.NewGuid();
            FullName = fullName;
            Location = location;
        }

        private Customer() {}

        public Order CreateOrder(List<OrderPosition> positions)
        {
            var order = new Order(positions, Location);
            Orders.Add(order);
            return order;
        }
    }
}
