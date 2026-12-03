# Online Store Payment System

A C# console demonstration of interfaces, abstract classes, inheritance and method overriding.

- IPayment defines Amount, ProcessPayment and RefundPayment.
- DigitalWallet implements IPayment and provides common refund logic.
- PayPalPayment overrides ProcessPayment and checks IsConnected.
- Program tests a successful payment, refund and disconnected wallet.

This is a simulation. No real payments are processed.

Run with .NET 8:

```sh
dotnet run --project 05-Payment-System/PaymentSystem.csproj
```
