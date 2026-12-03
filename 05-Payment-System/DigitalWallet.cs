using System;

public abstract class DigitalWallet : IPayment
{
    public double Amount { get; set; }
    public string WalletId = string.Empty;
    public bool IsConnected;

    public abstract void ProcessPayment();

    public void RefundPayment()
    {
        Console.WriteLine($"Refunding {Amount:F2} GEL to wallet {WalletId}.");
    }
}
