using System;
using Lesson15.Models;
using Lesson15.Exceptions;

class Program
{
    static void Main()
    {
        Bank bank = new Bank(1, 10000m);
        User user = new User(1, "Mate");
        BankAccount account = new BankAccount(1, 100m, user, bank);

        bank.AddAccount(account);
        user.AddAccount(account);

        while (true)
        {
            Console.WriteLine($"\nBank account | {user.Fullname} | {account.Balance:F2} GEL");
            Console.WriteLine("1. Account information");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. Change name");
            Console.WriteLine("5. Bank accounts");
            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");

            string? choice = Console.ReadLine();
            if (choice == null || choice == "0") break;

            if (choice == "2" || choice == "3")
            {
                Console.Write("Amount: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
                {
                    Console.WriteLine("Invalid amount.");
                    continue;
                }

                try
                {
                    if (choice == "2")
                        account.Deposit(amount);
                    else
                        account.WithDraw(amount);

                    Console.WriteLine($"Successful transaction. Balance: {account.Balance:F2} GEL");
                }
                catch (InsufficientBalanceException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    Console.WriteLine("Transaction is done!");
                }
                continue;
            }

            switch (choice)
            {
                case "1":
                    Console.WriteLine($"User: {user}");
                    Console.WriteLine($"Account ID: {account.Id}");
                    Console.WriteLine($"Card number: {account.Card.CardNumber}");
                    Console.WriteLine($"Balance: {account.Balance:F2} GEL");
                    break;
                case "4":
                    Console.Write("New full name: ");
                    try
                    {
                        user.ChangeFullname(Console.ReadLine() ?? "");
                        Console.WriteLine("Name changed.");
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    break;
                case "5":
                    Console.WriteLine($"Bank budget: {bank.Budget:F2} GEL");
                    foreach (BankAccount item in bank.GetBankAccounts())
                        Console.WriteLine($"{item.Id}: {item.User.Fullname} | {item.Balance:F2} GEL");
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }
        }
    }
}
