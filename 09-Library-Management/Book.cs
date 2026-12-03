public class Book
{
    public int Id { get; }
    public string Title { get; }
    public string Author { get; }
    public int Year { get; }

    public Book(int id, string title, string author, int year)
    {
        if (id <= 0 || string.IsNullOrWhiteSpace(title) ||
            string.IsNullOrWhiteSpace(author) || year <= 0)
            throw new ArgumentException("Invalid book information.");

        Id = id;
        Title = title.Trim();
        Author = author.Trim();
        Year = year;
    }

    public override string ToString()
    {
        return $"{Id}. {Title} - {Author} ({Year})";
    }
}
