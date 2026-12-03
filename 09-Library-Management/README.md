# Library Management System

C# console application demonstrating generic collections without LINQ or lambda expressions.

- Dictionary<int, Book>: catalog and ID lookup via TryGetValue.
- SortedList<string, List<Book>>: alphabetical author groups.
- Dictionary<int, Queue<string>>: waiting readers per book, FIFO handover on return.
- LinkedList<Book>: five most recently viewed distinct books.
- Stack<Book>: addition history, undo removes the book from all indexes, queues, borrower tracking and recent views.
- List<Book>: books published within an inclusive year range.

An additional dictionary tracks current borrowers. The console menu handles invalid input with try-catch. Data is stored in memory during the session.

Run with .NET 8:

```sh
dotnet run --project 09-Library-Management/LibraryManagement.csproj
```

Suggested test: add a book, borrow it as one reader, borrow it as another reader, return it, and confirm the next reader receives it. Find six different books to test recent history. Undo the latest addition and check the catalog, author groups, waiting queue, and recent views.
