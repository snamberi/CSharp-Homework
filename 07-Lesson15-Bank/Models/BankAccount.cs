using System;
using Lesson15.Exceptions;

namespace Lesson15.Models
{
    internal class BankAccount
    {
        public int Id { get; set; }
        public decimal Balance { get; private set; }
        public CardStruct Card { get; init; } = new CardStruct();
        public User User { get; set; } = new User();
        public Bank Bank { get; set; } = new Bank();

        public BankAccount() { }

        public BankAccount(int id, decimal balance, User user, Bank bank)
        {
            if (balance < 0) throw new ArgumentOutOfRangeException(nameof(balance));
            Id = id;
            Balance = balance;
            User = user;
            Bank = bank;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be positive.");

            Balance += amount;
        }

        public bool WithDraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Amount must be positive.");

            if (Balance < amount)
                throw new InsufficientBalanceException("Insufficient balance.");

            Balance -= amount;
            return true;
        }
    }
}
