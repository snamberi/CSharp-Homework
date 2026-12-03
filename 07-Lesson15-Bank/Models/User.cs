using System;

namespace Lesson15.Models
{
    internal class User
    {
        public int Id { get; set; }
        public string Fullname { get; private set; } = string.Empty;
        public BankAccount[] BankAccounts { get; private set; } = Array.Empty<BankAccount>();

        public User() { }

        public User(int id, string fullname)
        {
            Id = id;
            ChangeFullname(fullname);
        }

        public void ChangeFullname(string fullname)
        {
            if (string.IsNullOrWhiteSpace(fullname))
                throw new ArgumentException("Name cannot be empty.");

            Fullname = fullname;
        }

        public void AddAccount(BankAccount account)
        {
            BankAccount[] accounts = BankAccounts;
            Array.Resize(ref accounts, accounts.Length + 1);
            accounts[accounts.Length - 1] = account;
            BankAccounts = accounts;
        }

        public override string ToString()
        {
            return $"{Id}: {Fullname}";
        }
    }
}
