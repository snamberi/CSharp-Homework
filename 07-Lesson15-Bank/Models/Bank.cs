using System;

namespace Lesson15.Models
{
    internal class Bank
    {
        public int Id { get; set; }
        public decimal Budget { get; private set; }
        public BankAccount[] BankAccounts { get; private set; } = Array.Empty<BankAccount>();

        public Bank() { }

        public Bank(int id, decimal budget)
        {
            if (budget < 0) throw new ArgumentOutOfRangeException(nameof(budget));
            Id = id;
            Budget = budget;
        }

        public void IncreaseBudget(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Amount must be positive.");
            Budget += amount;
        }

        public BankAccount[] GetBankAccounts()
        {
            return (BankAccount[])BankAccounts.Clone();
        }

        public void AddAccount(BankAccount account)
        {
            if (Array.Exists(BankAccounts, a => a.Id == account.Id))
                throw new ArgumentException("Account already exists.");

            BankAccount[] accounts = BankAccounts;
            Array.Resize(ref accounts, accounts.Length + 1);
            accounts[accounts.Length - 1] = account;
            BankAccounts = accounts;
        }
    }
}
