public enum RoleEnum
{
    User,
    Lecturer,
    Student
}

public enum SubjectEnum
{
    Mathematics,
    Programming,
    English
}

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public int UserAge { get; set; }
    public RoleEnum UserRole { get; set; }

    public User()
    {
    }

    public User(int id, string username, int userAge, RoleEnum userRole)
    {
        Id = id;
        Username = username;
        UserAge = userAge;
        UserRole = userRole;
    }

    public virtual string GetInfo()
    {
        return $"Id: {Id}, Username: {Username}, Age: {UserAge}, Role: {UserRole}";
    }
}
