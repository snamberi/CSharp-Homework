public class Medicine
{
    public int Id { get; }
    public string Name { get; }
    public MEDICINE_PURPOSE Purpose { get; }
    public decimal Price { get; private set; }
    public int Stock { get; private set; }

    public Medicine(int id, string name, MEDICINE_PURPOSE purpose, decimal price, int stock)
    {
        if (id <= 0 || string.IsNullOrWhiteSpace(name) || price <= 0 || stock < 0)
            throw new ArgumentException("Invalid medicine information.");

        Id = id;
        Name = name.Trim();
        Purpose = purpose;
        Price = price;
        Stock = stock;
    }

    public void Restock(int quantity)
    {
        if (quantity <= 0)
            throw new InvalidQuantityException("Quantity must be positive.");

        Stock = checked(Stock + quantity);
    }

    public void SetPrice(decimal price)
    {
        if (price <= 0)
            throw new ArgumentException("Price must be positive.");

        Price = price;
    }

    public void Sell(int quantity)
    {
        if (quantity <= 0)
            throw new InvalidQuantityException("Quantity must be positive.");

        if (quantity > Stock)
            throw new InsufficientStockException("There is not enough stock.");

        Stock -= quantity;
    }

    public override string ToString()
    {
        return $"{Id}. {Name} | {Purpose} | {Price:F2} GEL | Stock: {Stock}";
    }
}
