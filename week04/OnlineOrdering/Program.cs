using System;

class Program
{
    static void Main(string[] args)
    {

        Address address1 = new Address("1600 Amphitheatre Parkway", "Mountain View", "California", "USA");
        Customer customer1 = new Customer("Robert Crowthler", address1);
        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("24-piece set of markers", "P001", 5.00m, 2));
        order1.AddProduct(new Product("NoteBook", "P002", 1.50m, 5));
        order1.AddProduct(new Product("Backpack", "P003", 13.00m, 1));

        Address address2 = new Address("Los pinos No. 10A", "Mazatlan Sinaloa", "México", "MEX");
        Customer customer2 = new Customer("Xadahy Espinoza", address2);
        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Evening dress", "P194", 31.00m, 1));
        order2.AddProduct(new Product("Hair clips", "P202", 1.50m, 7));
        order2.AddProduct(new Product("Sneakers", "P948", 15.00m, 1));

        DisplayOrder(order1, 0596);
        DisplayOrder(order2, 0597);
    }

    static void DisplayOrder(Order order, int orderNumber)
    {
        Console.WriteLine("\n============================");
        Console.WriteLine($"Order No. {orderNumber}");
        Console.WriteLine("============================\n");

        Console.WriteLine($"Packing Label: \n{order.GetPackingLabel()}");
        Console.WriteLine($"\nShipping Label: \n{order.GetShippingLabel()}\n");
        Console.WriteLine($"Total Price: {order.GetTotalCost():F2}\n");

    }
}