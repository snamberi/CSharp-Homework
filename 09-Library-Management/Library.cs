using System;
using System.Collections.Generic;

public class Library
{
    private readonly Dictionary<int, Book> books = new();
    private readonly SortedList<string, List<Book>> authors =
        new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<int, Queue<string>> waitingLists = new();
    private readonly LinkedList<Book> recentlyViewed = new();
    private readonly Stack<Book> addedHistory = new();

    // Tracks who currently has a book.
    private readonly Dictionary<int, string> borrowers = new();

    public void AddBook(Book book)
    {
        if (books.ContainsKey(book.Id))
            throw new ArgumentException("A book with this ID already exists.");

        books.Add(book.Id, book);

        if (!authors.TryGetValue(book.Author, out List<Book>? authorBooks))
        {
            authorBooks = new List<Book>();
            authors.Add(book.Author, authorBooks);
        }

        authorBooks.Add(book);
        waitingLists.Add(book.Id, new Queue<string>());
        addedHistory.Push(book);
    }

    public bool RemoveBook(int id)
    {
        if (!books.TryGetValue(id, out Book? book))
            return false;

        RemoveFromCollections(book);
        RemoveFromHistory(book);
        return true;
    }

    private void RemoveFromCollections(Book book)
    {
        books.Remove(book.Id);

        if (authors.TryGetValue(book.Author, out List<Book>? authorBooks))
        {
            authorBooks.Remove(book);
            if (authorBooks.Count == 0)
                authors.Remove(book.Author);
        }

        waitingLists.Remove(book.Id);
        borrowers.Remove(book.Id);
        recentlyViewed.Remove(book);
    }

    private void RemoveFromHistory(Book book)
    {
        Stack<Book> temporary = new();

        while (addedHistory.Count > 0)
        {
            Book item = addedHistory.Pop();
            if (item != book)
                temporary.Push(item);
        }

        while (temporary.Count > 0)
            addedHistory.Push(temporary.Pop());
    }

    public Book? FindBook(int id)
    {
        if (!books.TryGetValue(id, out Book? book))
            return null;

        recentlyViewed.Remove(book);
        recentlyViewed.AddFirst(book);

        if (recentlyViewed.Count > 5)
            recentlyViewed.RemoveLast();

        return book;
    }

    public bool Undo()
    {
        if (addedHistory.Count == 0)
            return false;

        Book last = addedHistory.Pop();
        RemoveFromCollections(last);
        return true;
    }

    public string BorrowBook(int id, string reader)
    {
        if (!books.TryGetValue(id, out Book? book))
            return "Book not found.";

        if (string.IsNullOrWhiteSpace(reader))
            throw new ArgumentException("Reader name cannot be empty.");

        reader = reader.Trim();

        if (!borrowers.TryGetValue(id, out string? currentReader))
        {
            borrowers.Add(id, reader);
            return $"{book.Title} was given to {reader}.";
        }

        Queue<string> queue = waitingLists[id];

        if (string.Equals(currentReader, reader, StringComparison.OrdinalIgnoreCase))
            return "This reader already has the book.";

        foreach (string waitingReader in queue)
            if (string.Equals(waitingReader, reader, StringComparison.OrdinalIgnoreCase))
                return "This reader is already in the waiting queue.";

        queue.Enqueue(reader);
        return $"{reader} was added to the waiting queue. Position: {queue.Count}.";
    }

    public string ReturnBook(int id)
    {
        if (!books.TryGetValue(id, out Book? book))
            return "Book not found.";

        if (!borrowers.ContainsKey(id))
            return "This book is not currently borrowed.";

        Queue<string> queue = waitingLists[id];

        if (queue.Count > 0)
        {
            string nextReader = queue.Dequeue();
            borrowers[id] = nextReader;
            return $"{book.Title} returned and given to {nextReader}.";
        }

        borrowers.Remove(id);
        return $"{book.Title} returned and is now available.";
    }

    public List<Book> GetBooksByYears(int from, int to)
    {
        if (from <= 0 || from > to)
            throw new ArgumentException("Invalid year range.");

        List<Book> result = new();

        foreach (Book book in books.Values)
            if (book.Year >= from && book.Year <= to)
                result.Add(book);

        return result;
    }

    public void PrintAllBooks()
    {
        if (books.Count == 0)
            Console.WriteLine("Library is empty.");

        foreach (Book book in books.Values)
        {
            string status = borrowers.TryGetValue(book.Id, out string? reader)
                ? $"Borrowed by {reader}"
                : "Available";
            Console.WriteLine($"{book} | {status}");
        }
    }

    public void PrintByAuthor()
    {
        if (authors.Count == 0)
            Console.WriteLine("No authors.");

        foreach (KeyValuePair<string, List<Book>> entry in authors)
        {
            Console.WriteLine(entry.Key + ":");
            foreach (Book book in entry.Value)
                Console.WriteLine("  " + book);
        }
    }

    public void PrintRecentlyViewed()
    {
        if (recentlyViewed.Count == 0)
            Console.WriteLine("No recently viewed books.");

        foreach (Book book in recentlyViewed)
            Console.WriteLine(book);
    }

    public void PrintWaitingList(int id)
    {
        if (!waitingLists.TryGetValue(id, out Queue<string>? queue))
        {
            Console.WriteLine("Book not found.");
            return;
        }

        if (queue.Count == 0)
            Console.WriteLine("No readers waiting.");

        int position = 1;
        foreach (string reader in queue)
            Console.WriteLine($"{position++}. {reader}");
    }
}
