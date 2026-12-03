using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<Product> products = new List<Product>
        {
            new Product("Keyboard", 85m, "Electronics"),
            new Product("Monitor", 350m, "Electronics"),
            new Product("Headphones", 150m, "Electronics"),
            new Product("Backpack", 60m, "Accessories"),
            new Product("Office Chair", 240m, "Furniture"),
            new Product("Notebook", 12m, "Stationery")
        };

        Console.WriteLine("Original products:");
        PrintAll(products, PrintFull);

        while (true)
        {
            Console.WriteLine("\n1. Apply 10% discount");
            Console.WriteLine("2. Add 18% VAT");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an operation: ");
            string? choice = Console.ReadLine();

            if (choice == "0" || choice == null)
                return;

            Func<decimal, decimal>? operation = null;

            if (choice == "1")
                operation = ApplyDiscount;
            else if (choice == "2")
                operation = AddVat;

            try
            {
                ChangePrices(products, operation);

                Console.WriteLine("\nShort product list:");
                PrintAll(products, PrintShort);

                Console.WriteLine("\nFull product list:");
                PrintAll(products, PrintFull);

                Console.WriteLine("\nExpensive products (price > 100):");
                List<Product> expensive = Filter(products, IsExpensive);
                PrintAll(expensive, PrintFull);

                Console.WriteLine("\nElectronics:");
                List<Product> electronics = Filter(products, IsElectronics);
                PrintAll(electronics, PrintFull);

                Func<List<Product>, decimal> total = GetTotal;
                Console.WriteLine($"\nTotal price: {total(products):F2} GEL");
                Console.WriteLine($"Electronics total: {total(electronics):F2} GEL");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    static decimal ApplyDiscount(decimal price)
    {
        return price * 0.90m;
    }

    static decimal AddVat(decimal price)
    {
        return price * 1.18m;
    }

    static void ChangePrices(List<Product> items, Func<decimal, decimal>? operation)
    {
        if (operation == null)
            throw new InvalidOperationException("No valid operation selected.");

        foreach (Product p in items)
            p.Price = operation(p.Price);
    }

    static void PrintShort(Product p)
    {
        Console.WriteLine(p.Name);
    }

    static void PrintFull(Product p)
    {
        Console.WriteLine($"{p.Name} | {p.Price:F2} GEL | {p.Category}");
    }

    static void PrintAll(List<Product> items, Action<Product>? printer)
    {
        if (printer == null)
            throw new InvalidOperationException("No printer selected.");

        foreach (Product p in items)
            printer(p);
    }

    static List<Product> Filter(List<Product> items, Predicate<Product>? condition)
    {
        if (condition == null)
            throw new InvalidOperationException("No filter selected.");

        List<Product> result = new List<Product>();

        foreach (Product p in items)
        {
            if (condition(p))
                result.Add(p);
        }

        return result;
    }

    static bool IsExpensive(Product p)
    {
        return p.Price > 100m;
    }

    static bool IsElectronics(Product p)
    {
        return p.Category == "Electronics";
    }

    static decimal GetTotal(List<Product> items)
    {
        decimal total = 0m;

        foreach (Product p in items)
            total += p.Price;

        return total;
    }
}
