using System;

class Program
{
    static void Main()
    {
        PayPalPayment payment = new PayPalPayment
        {
            Amount = 150.00,
            WalletId = "WALLET-001",
            IsConnected = true
        };

        payment.ProcessPayment();
        payment.RefundPayment();

        Console.WriteLine("\nTesting a disconnected wallet:");

        payment.IsConnected = false;
        payment.ProcessPayment();
    }
}
