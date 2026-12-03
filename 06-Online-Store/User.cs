public class User
{
    private static int nextId = 1;
    public int Id { get; }
    public string Username { get; }
    public decimal Balance { get; private set; }
    public Cart Cart { get; }

    public User(string username, decimal balance)
    {
        Id = nextId++;
        Username = username;
        Balance = balance;
        Cart = new Cart();
    }

    public bool Checkout()
    {
        if (Cart.Count == 0 || Cart.Total > Balance)
            return false;

        Balance -= Cart.Total;
        Cart.CompletePurchase();
        return true;
    }
}
