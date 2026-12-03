public class Lecturer : User
{
    public SubjectEnum Subject { get; set; }
    public int GroupCount { get; set; }

    public Lecturer() : base()
    {
        UserRole = RoleEnum.Lecturer;
    }

    public Lecturer(int id, string username, int userAge, SubjectEnum subject, int groupCount)
        : base(id, username, userAge, RoleEnum.Lecturer)
    {
        Subject = subject;
        GroupCount = groupCount;
    }

    public override string GetInfo()
    {
        return base.GetInfo() + $", Subject: {Subject}, Group count: {GroupCount}";
    }
}
