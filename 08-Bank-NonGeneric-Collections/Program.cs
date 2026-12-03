using System;
using System.Collections;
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

        Hashtable accountsById = new Hashtable();
        accountsById.Add(account.Id, account);
        int nextId = 2;

        while (true)
        {
            Console.WriteLine($"\nBank | {user.Fullname} | Account {account.Id} | {account.Balance:F2} GEL");
            Console.WriteLine("1. Account information");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. Change name");
            Console.WriteLine("5. Bank accounts");
            Console.WriteLine("6. Open new account");
            Console.WriteLine("7. Select account");
            Console.WriteLine("8. Transaction history");
            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");
            string? choice = Console.ReadLine();
            if (choice == null || choice == "0") break;

            try
            {
                switch (choice)
                {
                    case "1":
                        Console.WriteLine($"User: {user}");
                        Console.WriteLine($"Account ID: {account.Id}");
                        Console.WriteLine($"Card number: {account.Card.CardNumber}");
                        Console.WriteLine($"Balance: {account.Balance:F2} GEL");
                        break;
                    case "2":
                    case "3":
                        Console.Write("Amount: ");
                        if (!decimal.TryParse(Console.ReadLine(), out decimal amount))
                        {
                            Console.WriteLine("Invalid amount.");
                            break;
                        }
                        try
                        {
                            if (choice == "2") account.Deposit(amount);
                            else account.WithDraw(amount);
                            Console.WriteLine($"Successful transaction. Balance: {account.Balance:F2} GEL");
                        }
                        finally
                        {
                            Console.WriteLine("Transaction finished.");
                        }
                        break;
                    case "4":
                        Console.Write("New full name: ");
                        user.ChangeFullname(Console.ReadLine() ?? "");
                        Console.WriteLine("Name changed.");
                        break;
                    case "5":
                        Console.WriteLine($"Bank budget: {bank.Budget:F2} GEL");
                        foreach (BankAccount item in bank.GetBankAccounts())
                            Console.WriteLine($"{item.Id}: {item.User.Fullname} | {item.Balance:F2} GEL");
                        break;
                    case "6":
                        BankAccount newAccount = new BankAccount(nextId++, 0m, user, bank);
                        bank.AddAccount(newAccount);
                        user.AddAccount(newAccount);
                        accountsById.Add(newAccount.Id, newAccount);
                        Console.WriteLine($"Created account {newAccount.Id}.");
                        break;
                    case "7":
                        Console.Write("Account ID: ");
                        if (int.TryParse(Console.ReadLine(), out int id) &&
                            accountsById[id] is BankAccount selected)
                        {
                            account = selected;
                            Console.WriteLine($"Selected account {id}.");
                        }
                        else Console.WriteLine("Account not found.");
                        break;
                    case "8":
                        Queue history = account.GetTransactions();
                        if (history.Count == 0) Console.WriteLine("No transactions yet.");
                        foreach (string transaction in history)
                            Console.WriteLine(transaction);
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
            catch (InsufficientBalanceException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
