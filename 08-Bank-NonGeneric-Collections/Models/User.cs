using System;
using System.Collections;

namespace Lesson15.Models
{
    internal class User
    {
        public int Id { get; set; }
        public string Fullname { get; private set; } = string.Empty;
        private readonly ArrayList accounts = new ArrayList();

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
            if (!accounts.Contains(account))
                accounts.Add(account);
        }

        public ArrayList GetBankAccounts()
        {
            return (ArrayList)accounts.Clone();
        }

        public override string ToString() => $"{Id}: {Fullname}";
    }
}
