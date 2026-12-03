public class CartItem
{
    public Product Product { get; }
    public int Quantity { get; private set; }
    public decimal Total => Product.Price * Quantity;

    public CartItem(Product product, int quantity)
    {
        Product = product;
        Quantity = quantity;
    }

    public void AddQuantity(int quantity)
    {
        if (quantity > 0)
            Quantity += quantity;
    }
}
