public class User
{
    public int Id { get; }
    public string Username { get; }
    public USER_TYPE Type { get; }

    public User(int id, string username, USER_TYPE type)
    {
        Id = id;
        Username = username;
        Type = type;
    }
}
