# Assignment 08 - Bank with Non-Generic Collections

Based on assignment 07, the Lesson15 banking system. Account arrays have been replaced with non-generic collections from System.Collections.

- ArrayList: bank and user account storage.
- Hashtable: account lookup by ID.
- Queue: transaction history in chronological order.

Preserves deposits, withdrawals, custom exceptions, card GUIDs and name changes. Also supports creating and selecting accounts. No real transactions or database.

Requires .NET 10.

```sh
dotnet run --project 08-Bank-NonGeneric-Collections/BankCollections.csproj
```
