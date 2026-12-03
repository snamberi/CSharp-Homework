using System;

public class Cart
{
    private readonly CartItem?[] items;
    public int Count { get; private set; }

    public Cart(int capacity = 20)
    {
        items = new CartItem?[capacity];
    }

    public decimal Total
    {
        get
        {
            decimal sum = 0;
            for (int i = 0; i < Count; i++)
                sum += items[i]!.Total;
            return sum;
        }
    }

    public bool Add(Product product, int quantity)
    {
        if (quantity <= 0 || quantity > product.Stock)
            return false;

        for (int i = 0; i < Count; i++)
        {
            if (items[i]!.Product.Id == product.Id)
            {
                if (!product.TakeFromStock(quantity))
                    return false;
                items[i]!.AddQuantity(quantity);
                return true;
            }
        }

        if (Count == items.Length || !product.TakeFromStock(quantity))
            return false;

        items[Count++] = new CartItem(product, quantity);
        return true;
    }

    public bool Remove(int productId)
    {
        for (int i = 0; i < Count; i++)
        {
            CartItem item = items[i]!;
            if (item.Product.Id != productId)
                continue;

            item.Product.ReturnToStock(item.Quantity);
            for (int j = i; j < Count - 1; j++)
                items[j] = items[j + 1];

            items[--Count] = null;
            return true;
        }
        return false;
    }

    public void Display()
    {
        if (Count == 0)
        {
            Console.WriteLine("Your cart is empty.");
            return;
        }

        Console.WriteLine("\nYour cart:");
        for (int i = 0; i < Count; i++)
        {
            CartItem item = items[i]!;
            Console.WriteLine($"{item.Product.Id}. {item.Product.Name} x{item.Quantity} = {item.Total:F2} GEL");
        }
        Console.WriteLine($"Total: {Total:F2} GEL");
    }

    public void CompletePurchase()
    {
        Array.Clear(items, 0, Count);
        Count = 0;
    }
}
