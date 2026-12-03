# Lesson15 - Banking System

Recreated from the supplied Lesson15 project. Preserves the Bank, User, BankAccount and CardStruct models, decimal balances, arrays, GUID card numbers and the custom InsufficientBalanceException.

Completes the unfinished deposit, bank budget, account listing and name change methods. Adds a console menu and validates transaction amounts. The transaction flow demonstrates try, catch and finally.

This is a simulation; no real bank connection or persistent storage.

Requires .NET 10, matching the original lecture project.

```sh
dotnet run --project 07-Lesson15-Bank/Lesson15.csproj
```

To test the custom exception, choose Withdraw and enter 150 before making any deposits. The initial balance is 100 GEL.
