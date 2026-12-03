using System;
using System.Collections;

namespace Lesson15.Models
{
    internal class Bank
    {
        public int Id { get; set; }
        public decimal Budget { get; private set; }
        private readonly ArrayList accounts = new ArrayList();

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

        public ArrayList GetBankAccounts()
        {
            return (ArrayList)accounts.Clone();
        }

        public void AddAccount(BankAccount account)
        {
            foreach (BankAccount existing in accounts)
                if (existing.Id == account.Id)
                    throw new ArgumentException("Account already exists.");

            accounts.Add(account);
        }
    }
}
