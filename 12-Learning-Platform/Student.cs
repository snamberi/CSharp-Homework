using System.Collections.Generic;

public class Student : User
{
    public List<string> Skills { get; set; }

    public Student(int id, string fullname, int age, string email, List<string> skills)
        : base(id, fullname, age, email)
    {
        Skills = skills;
    }
}
