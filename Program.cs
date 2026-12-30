using System;
using System.Collections.Generic;
using System.Linq;

class Product
{
    public int Id;
    public string Name = "";
    public int Quantity;
    public decimal Price;
}

class Program
{
    static List<Product> inventory = new List<Product>();
    static int nextId = 1;

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n=== INVENTORY MANAGEMENT ===");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. View Products");
            Console.WriteLine("3. Update Stock");
            Console.WriteLine("4. Remove Product");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    AddProduct();
                    break;
                case "2":
                    ViewProducts();
                    break;
                case "3":
                    UpdateStock();
                    break;
                case "4":
                    RemoveProduct();
                    break;
                case "5":
                    Console.WriteLine("Thank you!");
                    return;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    static void AddProduct()
    {
        Product p = new Product();

        p.Id = nextId++;

        Console.Write("Enter product name: ");
        p.Name = Console.ReadLine() ?? "";

        Console.Write("Enter price: ");
        if (!decimal.TryParse(Console.ReadLine(), out p.Price))
        {
            Console.WriteLine("Invalid price.");
            return;
        }

        Console.Write("Enter quantity: ");
        if (!int.TryParse(Console.ReadLine(), out p.Quantity))
        {
            Console.WriteLine("Invalid quantity.");
            return;
        }

        inventory.Add(p);
        Console.WriteLine("Product added successfully!");
    }

    static void ViewProducts()
    {
        if (inventory.Count == 0)
        {
            Console.WriteLine("No products available.");
            return;
        }

        foreach (Product p in inventory)
        {
            Console.WriteLine($"ID: {p.Id}, Name: {p.Name}, Price: {p.Price}, Quantity: {p.Quantity}");
        }
    }

    static void UpdateStock()
    {
        Console.Write("Enter product ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
            return;

        Product? p = inventory.FirstOrDefault(x => x.Id == id);

        if (p == null)
        {
            Console.WriteLine("Product not found.");
            return;
        }

        Console.Write("Enter new stock quantity: ");
        if (int.TryParse(Console.ReadLine(), out int quantity) && quantity >= 0)
        {
            p.Quantity = quantity;
            Console.WriteLine("Stock updated successfully!");
        }
        else
        {
            Console.WriteLine("Invalid quantity.");
        }
    }

    static void RemoveProduct()
    {
        Console.Write("Enter product ID: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
            return;

        Product? p = inventory.FirstOrDefault(x => x.Id == id);

        if (p == null)
        {
            Console.WriteLine("Product not found.");
            return;
        }

        inventory.Remove(p);
        Console.WriteLine("Product removed successfully!");
    }
}
