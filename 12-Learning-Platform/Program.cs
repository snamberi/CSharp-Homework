using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<User> users = new List<User>
        {
            new Student(1, "Alex Reed", 17, "alex@example.com", new() { "C#", "SQL" }),
            new Student(2, "Nina Cole", 16, "nina@example.com", new() { "HTML", "CSS" }),
            new Student(3, "David Lane", 18, "david@example.com", new() { "C#", "SQL", "Git" }),
            new Student(4, "Mia Hart", 20, "mia@example.com", new() { "Python", "SQL" }),
            new Student(5, "Liam Stone", 22, "liam@example.com", new() { "C#", "JavaScript" }),
            new Student(6, "Eva Brooks", 25, "eva@example.com", new() { "SQL", "C#" }),
            new Student(7, "Noah Ellis", 19, "noah@example.com", new() { "Git", "HTML" }),
            new Student(8, "Iris West", 27, "iris@example.com", new() { "Python", "Git" }),
            new Student(9, "Theo Park", 17, "theo@example.com", new() { "C#", "CSS" }),
            new Student(10, "Anna Gray", 42, "anna@example.com", new() { "SQL", "Excel" }),
            new Lecturer(11, "James Hill", 35, "james@example.com"),
            new Lecturer(12, "Emma Scott", 41, "emma@example.com"),
            new Lecturer(13, "Daniel Ford", 40, "daniel@example.com"),
            new Lecturer(14, "Sarah Green", 38, "sarah@example.com"),
            new Lecturer(15, "Lucas King", 49, "lucas@example.com")
        };

        List<Course> courses = new List<Course>
        {
            new Course(1, "C# Fundamentals", 11, 250m),
            new Course(2, "SQL Databases", 12, 300m),
            new Course(3, "Web Development", 13, 280m),
            new Course(4, "Advanced C#", 11, 450m),
            new Course(5, "Python Basics", 14, 200m),
            new Course(6, "Database Design", 12, 350m)
        };

        List<Student> students = users.OfType<Student>().ToList();
        List<Lecturer> lecturers = users.OfType<Lecturer>().ToList();

        // 1. Age groups: under 18, 18-40 inclusive, and over 40.
        Console.WriteLine("1. Age groups");
        var ageGroups = users.GroupBy(u => u.Age < 18 ? "Under 18" :
            u.Age <= 40 ? "18-40" : "Over 40");

        foreach (var group in ageGroups)
            Console.WriteLine($"{group.Key}: {group.Count()} users");

        // 2. Join courses and lecturers, ordered by descending price.
        Console.WriteLine("\n2. Courses and lecturers");
        var courseDetails = courses.Join(
            lecturers,
            course => course.LecturerId,
            lecturer => lecturer.Id,
            (course, lecturer) => new
            {
                course.Title,
                LecturerName = lecturer.Fullname,
                course.Price
            })
            .OrderByDescending(item => item.Price);

        foreach (var item in courseDetails)
            Console.WriteLine($"{item.Title} - {item.LecturerName} - {item.Price:F2} GEL");

        // 3. Flatten skill lists and remove duplicates.
        Console.WriteLine("\n3. Unique student skills");
        var skills = students.SelectMany(s => s.Skills).Distinct().OrderBy(s => s);

        foreach (string skill in skills)
            Console.WriteLine(skill);

        // 4. Find students present in both skill groups using Intersect.
        Console.WriteLine("\n4. Students who know C# and SQL");
        var csharpStudents = students.Where(s => s.Skills.Contains("C#"));
        var sqlStudents = students.Where(s => s.Skills.Contains("SQL"));
        var bothSkills = csharpStudents.Intersect(sqlStudents);

        foreach (Student student in bothSkills)
            Console.WriteLine(student.Fullname);

        // 5. Paginate users, five per page.
        Console.WriteLine("\n5. Users by page");
        const int pageSize = 5;
        int pageCount = (users.Count + pageSize - 1) / pageSize;

        for (int page = 0; page < pageCount; page++)
        {
            Console.WriteLine($"Page {page + 1}/{pageCount}");

            var pageUsers = users.OrderBy(u => u.Id)
                .Skip(page * pageSize).Take(pageSize);

            foreach (User user in pageUsers)
                Console.WriteLine($"  {user.Id}. {user.Fullname}");
        }

        // 6. Convert users into a dictionary.
        Console.WriteLine("\n6. User dictionary");
        Dictionary<int, string> userDictionary =
            users.ToDictionary(u => u.Id, u => u.Fullname);

        foreach (var entry in userDictionary)
            Console.WriteLine($"{entry.Key}: {entry.Value}");

        // 7. Check whether every lecturer teaches at least one course.
        Console.WriteLine("\n7. All lecturers have courses?");
        bool allHaveCourses = lecturers.All(l =>
            courses.Any(c => c.LecturerId == l.Id));

        Console.WriteLine(allHaveCourses ? "Yes" : "No");

        // Bonus. Include lecturers who have no courses.
        Console.WriteLine("\nBonus: Course count per lecturer");
        var counts = lecturers.GroupJoin(
            courses,
            lecturer => lecturer.Id,
            course => course.LecturerId,
            (lecturer, lecturerCourses) => new
            {
                lecturer.Fullname,
                Count = lecturerCourses.Count()
            });

        foreach (var item in counts)
            Console.WriteLine($"{item.Fullname}: {item.Count} course(s)");
    }
}
