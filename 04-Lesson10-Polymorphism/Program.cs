using System;

class Program
{
    static void Main()
    {
        User[] users =
        {
            new Lecturer(1, "Alex", 35, SubjectEnum.Programming, 3),
            new Student(2, "David", 18, "IT-101", SubjectEnum.Programming),
            new User(3, "Maria", 24, RoleEnum.User),
            new Student
            {
                Id = 4,
                Username = "Anna",
                UserAge = 19,
                Group = "IT-102",
                Subject = SubjectEnum.Mathematics
            }
        };

        foreach (User user in users)
        {
            Console.WriteLine(user.GetInfo());
        }
    }
}
