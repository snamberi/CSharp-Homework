using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Library library = new Library();

        while (true)
        {
            Console.WriteLine("\nLibrary Management");
            Console.WriteLine("1. Add book");
            Console.WriteLine("2. Remove book");
            Console.WriteLine("3. Find book by ID");
            Console.WriteLine("4. Show all books");
            Console.WriteLine("5. Books grouped by author");
            Console.WriteLine("6. Borrow book / join waiting queue");
            Console.WriteLine("7. Return book");
            Console.WriteLine("8. Show waiting queue");
            Console.WriteLine("9. Recently viewed books");
            Console.WriteLine("10. Undo last addition");
            Console.WriteLine("11. Search by publication years");
            Console.WriteLine("0. Exit");

            try
            {
                int choice = ReadInt("Choose: ");

                switch (choice)
                {
                    case 0:
                        return;
                    case 1:
                        int id = ReadInt("ID: ");
                        string title = ReadText("Title: ");
                        string author = ReadText("Author: ");
                        int year = ReadInt("Year: ");
                        library.AddBook(new Book(id, title, author, year));
                        Console.WriteLine("Book added.");
                        break;
                    case 2:
                        Console.WriteLine(library.RemoveBook(ReadInt("ID: "))
                            ? "Book removed." : "Book not found.");
                        break;
                    case 3:
                        Book? found = library.FindBook(ReadInt("ID: "));
                        Console.WriteLine(found == null ? "Book not found." : found.ToString());
                        break;
                    case 4:
                        library.PrintAllBooks();
                        break;
                    case 5:
                        library.PrintByAuthor();
                        break;
                    case 6:
                        int borrowId = ReadInt("Book ID: ");
                        string reader = ReadText("Reader name: ");
                        Console.WriteLine(library.BorrowBook(borrowId, reader));
                        break;
                    case 7:
                        Console.WriteLine(library.ReturnBook(ReadInt("Book ID: ")));
                        break;
                    case 8:
                        library.PrintWaitingList(ReadInt("Book ID: "));
                        break;
                    case 9:
                        library.PrintRecentlyViewed();
                        break;
                    case 10:
                        Console.WriteLine(library.Undo()
                            ? "Last book addition undone." : "Nothing to undo.");
                        break;
                    case 11:
                        int from = ReadInt("From year: ");
                        int to = ReadInt("To year: ");
                        List<Book> results = library.GetBooksByYears(from, to);
                        if (results.Count == 0)
                            Console.WriteLine("No matching books.");
                        foreach (Book book in results)
                            Console.WriteLine(book);
                        break;
                    default:
                        Console.WriteLine("Invalid menu option.");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Enter a valid whole number.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Number is too large or too small.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (System.IO.EndOfStreamException)
            {
                return;
            }
        }
    }

    static string ReadText(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? throw new System.IO.EndOfStreamException();
    }

    static int ReadInt(string prompt)
    {
        return int.Parse(ReadText(prompt));
    }
}
