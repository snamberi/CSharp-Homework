using System;

class Program
{
    static void Main()
    {
        Calculator calculator = new Calculator();

        while (true)
        {
            Console.WriteLine("\nCalculator");
            Console.WriteLine("1. Addition");
            Console.WriteLine("2. Subtraction");
            Console.WriteLine("3. Multiplication");
            Console.WriteLine("4. Division");
            Console.WriteLine("5. Remainder");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an operation: ");

            string? choice = Console.ReadLine();

            if (choice == "0" || choice == null)
                break;

            if (choice != "1" && choice != "2" && choice != "3" &&
                choice != "4" && choice != "5")
            {
                Console.WriteLine("Invalid operation.");
                continue;
            }

            Console.Write("Enter first number: ");
            if (!double.TryParse(Console.ReadLine(), out double a))
            {
                Console.WriteLine("Invalid number.");
                continue;
            }

            Console.Write("Enter second number: ");
            if (!double.TryParse(Console.ReadLine(), out double b))
            {
                Console.WriteLine("Invalid number.");
                continue;
            }

            try
            {
                double result;

                switch (choice)
                {
                    case "1":
                        result = calculator.Add(a, b);
                        break;
                    case "2":
                        result = calculator.Subtract(a, b);
                        break;
                    case "3":
                        result = calculator.Multiply(a, b);
                        break;
                    case "4":
                        result = calculator.Divide(a, b);
                        break;
                    case "5":
                        result = calculator.Remainder(a, b);
                        break;
                    default:
                        continue;
                }

                Console.WriteLine($"Result: {result}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
