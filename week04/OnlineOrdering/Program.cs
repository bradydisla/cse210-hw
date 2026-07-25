using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // --- Order 1: Customer in the USA ---
        Address address1 = new Address("123 Maple Street", "Rexburg", "Idaho", "USA");
        Customer customer1 = new Customer("Alice Johnson", address1);

        List<Product> products1 = new List<Product>
        {
            new Product("Wireless Mouse", "P1001", 19.99, 2),
            new Product("Mechanical Keyboard", "P1002", 79.99, 1),
            new Product("USB-C Cable", "P1003", 9.50, 3)
        };

        Order order1 = new Order(products1, customer1);

        // --- Order 2: Customer outside the USA ---
        Address address2 = new Address("45 King's Road", "Toronto", "Ontario", "Canada");
        Customer customer2 = new Customer("Marcus Lee", address2);

        List<Product> products2 = new List<Product>
        {
            new Product("Desk Lamp", "P2001", 24.99, 1),
            new Product("Notebook Set", "P2002", 12.75, 4)
        };

        Order order2 = new Order(products2, customer2);

        List<Order> orders = new List<Order> { order1, order2 };

        int orderNumber = 1;
        foreach (Order order in orders)
        {
            Console.WriteLine($"===== Order {orderNumber} =====");

            Console.WriteLine("--- Packing Label ---");
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine();

            Console.WriteLine("--- Shipping Label ---");
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine();

            Console.WriteLine($"Total Price: ${order.GetTotalPrice():0.00}");
            Console.WriteLine();
            Console.WriteLine();

            orderNumber++;
        }
    }
}