public class Product
{
    private static int nextId = 1;
    public int Id { get; }
    public string Name { get; }
    public decimal Price { get; }
    public int Stock { get; private set; }

    public Product(string name, decimal price, int stock)
    {
        Id = nextId++;
        Name = name;
        Price = price;
        Stock = stock;
    }

    public bool TakeFromStock(int quantity)
    {
        if (quantity <= 0 || quantity > Stock)
            return false;

        Stock -= quantity;
        return true;
    }

    public void ReturnToStock(int quantity)
    {
        if (quantity > 0)
            Stock += quantity;
    }
}
