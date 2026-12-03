using System;

class Program
{
    static void Main()
    {
        int students = ReadNumber("Number of students: ", 1, int.MaxValue);
        int subjects = ReadNumber("Number of subjects: ", 1, int.MaxValue);

        int[,] grades = new int[students, subjects];

        for (int i = 0; i < students; i++)
        {
            for (int j = 0; j < subjects; j++)
            {
                grades[i, j] = ReadNumber($"Student {i + 1}, subject {j + 1}: ", 0, 100);
            }
        }

        Console.WriteLine("\nGrades table:");
        Console.Write("Student".PadRight(12));
        for (int j = 0; j < subjects; j++)
        {
            Console.Write($"S{j + 1}".PadLeft(8));
        }
        Console.WriteLine();

        int highest = grades[0, 0];
        int above90 = 0;

        for (int i = 0; i < students; i++)
        {
            Console.Write($"Student {i + 1}".PadRight(12));
            for (int j = 0; j < subjects; j++)
            {
                Console.Write(grades[i, j].ToString().PadLeft(8));

                if (grades[i, j] > highest)
                    highest = grades[i, j];

                if (grades[i, j] > 90)
                    above90++;
            }
            Console.WriteLine();
        }

        Console.WriteLine("\nStudent results:");
        for (int i = 0; i < students; i++)
        {
            long sum = 0;

            for (int j = 0; j < subjects; j++)
            {
                sum += grades[i, j];
            }

            double average = (double)sum / subjects;
            Console.WriteLine($"Student {i + 1}: Total = {sum}, Average = {average:F2}");
        }

        Console.WriteLine($"\nHighest grade: {highest}");
        Console.WriteLine($"Number of grades above 90: {above90}");
    }

    static int ReadNumber(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int number) &&
                number >= min && number <= max)
            {
                return number;
            }

            Console.WriteLine($"Enter a whole number from {min} to {max}.");
        }
    }
}
