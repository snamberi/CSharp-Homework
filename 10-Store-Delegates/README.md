# Lesson 16 - Online Store Delegates

Follows the supplied lecture guide: Action, Func and Predicate.

- Six products with decimal prices and different categories.
- Func<decimal, decimal>: ApplyDiscount (-10%) and AddVat (+18%).
- Action<Product>: PrintAll calls PrintShort and PrintFull.
- Predicate<Product>: Filter calls IsExpensive (>100) and IsElectronics.
- Func<List<Product>, decimal>: GetTotal calculates the price sum.
- InvalidOperationException and try-catch for an invalid operation.

All delegates use named methods. No lambda expressions, anonymous methods or LINQ.

Prices are updated in memory after each selected operation; subsequent operations apply to the current prices.

Run with .NET 8:

```sh
dotnet run --project 10-Store-Delegates/StoreDelegates.csproj
```
