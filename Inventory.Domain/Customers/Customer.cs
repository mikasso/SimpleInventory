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

        private readonly List<Order> _orders;

        public Customer(string fullName, Location location)
        {
            Id = Guid.NewGuid();
            FullName = fullName;
            Location = location;
        }

        public Guid CreateOrder(IEnumerable<OrderPosition> positions)
        {
            var order = new Order(positions, Location);
            _orders.Add(order);
            return order.Id;
        }
    }
}
