public class Course
{
    public int Id { get; set; }
    public string Title { get; set; }
    public int LecturerId { get; set; }
    public decimal Price { get; set; }

    public Course(int id, string title, int lecturerId, decimal price)
    {
        Id = id;
        Title = title;
        LecturerId = lecturerId;
        Price = price;
    }
}
