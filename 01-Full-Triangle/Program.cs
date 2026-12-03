using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter triangle height: ");
        if (!int.TryParse(Console.ReadLine(), out int height) || height < 1)
        {
            Console.WriteLine("Enter a positive whole number.");
            return;
        }

        for (int i = 1; i <= height; i++)
        {
            for (int j = 0; j < height - i; j++)
            {
                Console.Write(" ");
            }

            for (int j = 0; j < 2 * i - 1; j++)
            {
                Console.Write("*");
            }

            Console.WriteLine();
        }
    }
}
