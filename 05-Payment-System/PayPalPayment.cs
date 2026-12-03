using System;

public class PayPalPayment : DigitalWallet
{
    public override void ProcessPayment()
    {
        if (IsConnected)
        {
            Console.WriteLine($"PayPal payment of {Amount:F2} GEL completed successfully.");
        }
        else
        {
            Console.WriteLine("Payment failed: wallet is not connected.");
        }
    }
}
