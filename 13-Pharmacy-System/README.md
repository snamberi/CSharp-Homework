# Pharmacy Management System

Interactive C# console simulation using OOP, generic collections, LINQ and custom exceptions.

Required classes: User, Pharmacy, Medicine and SoldMecidine (assignment spelling). Required enums: MEDICINE_PURPOSE and USER_TYPE (ADMIN and REGULAR only).

Admin: inventory creation, restocking, price changes, removal, low-stock report and sales analytics. Regular: browsing, name search, purpose filtering, simulated purchase and own sales history.

LINQ: Where, Any, FirstOrDefault, OrderBy, OrderByDescending, Sum, GroupBy, Select and ToList. Generic collections: List<T> and Dictionary<TKey, TValue>.

The role selector is a classroom demonstration, not secure authentication. Products are fictional, no real medical recommendations or transactions are provided, and data lasts for the current session only.

Run with .NET 8:

```sh
dotnet run --project 13-Pharmacy-System/PharmacySystem.csproj
```
