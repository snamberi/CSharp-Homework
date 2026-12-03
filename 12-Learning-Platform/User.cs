public class User
{
    public int Id { get; set; }
    public string Fullname { get; set; }
    public int Age { get; set; }
    public string Email { get; set; }

    public User(int id, string fullname, int age, string email)
    {
        Id = id;
        Fullname = fullname;
        Age = age;
        Email = email;
    }
}
