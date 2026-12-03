public class Student : User
{
    public string Group { get; set; } = string.Empty;
    public SubjectEnum Subject { get; set; }

    public Student() : base()
    {
        UserRole = RoleEnum.Student;
    }

    public Student(int id, string username, int userAge, string group, SubjectEnum subject)
        : base(id, username, userAge, RoleEnum.Student)
    {
        Group = group;
        Subject = subject;
    }

    public override string GetInfo()
    {
        return base.GetInfo() + $", Group: {Group}, Subject: {Subject}";
    }
}
