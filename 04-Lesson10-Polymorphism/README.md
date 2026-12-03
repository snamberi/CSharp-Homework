# Lesson10 - Polymorphism

User defines a virtual GetInfo() method. Lecturer and Student inherit User, use base constructors, and override GetInfo() to include their own properties.

Program stores all three types in a User[] array and calls GetInfo() in a foreach loop. C# selects the implementation according to each object's runtime type.

The original lecture project was not supplied, so this is a standalone implementation of the assignment.

Run with .NET 8:

```sh
dotnet run --project 04-Lesson10-Polymorphism/Lesson10.csproj
```
