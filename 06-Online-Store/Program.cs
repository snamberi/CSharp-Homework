using System;

class Program
{
    static void Main()
    {
        Product[] products =
        {
            new Product("Keyboard", 85m, 12),
            new Product("Mouse", 45m, 15),
            new Product("Headphones", 120m, 8),
            new Product("Monitor", 350m, 5),
            new Product("USB Cable", 15m, 20)
        };

        Console.Write("Enter your username: ");
        string username = Console.ReadLine() ?? "";
        if (string.IsNullOrWhiteSpace(username))
            username = "Guest";

        User user = new User(username, 500m);

        while (true)
        {
            Console.WriteLine($"\nOnline Store | {user.Username} | Balance: {user.Balance:F2} GEL");
            Console.WriteLine("1. Browse products");
            Console.WriteLine("2. Add to cart");
            Console.WriteLine("3. View cart");
            Console.WriteLine("4. Remove item");
            Console.WriteLine("5. Checkout");
            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");

            string? choice = Console.ReadLine();
            if (choice == "0" || choice == null)
                break;

            switch (choice)
            {
                case "1":
                    ShowProducts(products);
                    break;
                case "2":
                    ShowProducts(products);
                    Console.Write("Product ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int id))
                    {
                        Console.WriteLine("Invalid ID.");
                        break;
                    }

                    Product? selected = FindProduct(products, id);
                    if (selected == null)
                    {
                        Console.WriteLine("Product not found.");
                        break;
                    }

                    Console.Write("Quantity: ");
                    if (!int.TryParse(Console.ReadLine(), out int quantity))
                    {
                        Console.WriteLine("Invalid quantity.");
                        break;
                    }

                    Console.WriteLine(user.Cart.Add(selected, quantity)
                        ? "Added to cart."
                        : "Unable to add item. Check stock and quantity.");
                    break;
                case "3":
                    user.Cart.Display();
                    break;
                case "4":
                    user.Cart.Display();
                    Console.Write("Product ID to remove: ");
                    if (int.TryParse(Console.ReadLine(), out int removeId) && user.Cart.Remove(removeId))
                        Console.WriteLine("Item removed.");
                    else
                        Console.WriteLine("Item not found.");
                    break;
                case "5":
                    if (user.Cart.Count == 0)
                    {
                        Console.WriteLine("Your cart is empty.");
                        break;
                    }
                    decimal total = user.Cart.Total;
                    Console.WriteLine(user.Checkout()
                        ? $"Purchase successful. Paid {total:F2} GEL."
                        : "Insufficient balance.");
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }

    static void ShowProducts(Product[] products)
    {
        Console.WriteLine("\nAvailable products:");
        foreach (Product product in products)
            Console.WriteLine($"{product.Id}. {product.Name} | {product.Price:F2} GEL | Stock: {product.Stock}");
    }

    static Product? FindProduct(Product[] products, int id)
    {
        foreach (Product product in products)
            if (product.Id == id)
                return product;

        return null;
    }
}
