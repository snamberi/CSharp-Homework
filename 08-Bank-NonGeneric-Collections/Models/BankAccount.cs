using System;
using System.Collections;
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

        private readonly Queue transactions = new Queue();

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
            if (amount <= 0) throw new ArgumentException("Amount must be positive.");
            Balance += amount;
            transactions.Enqueue($"Deposit: {amount:F2} GEL");
        }

        public bool WithDraw(decimal amount)
        {
            if (amount <= 0) throw new ArgumentException("Amount must be positive.");
            if (Balance < amount)
                throw new InsufficientBalanceException("Insufficient balance.");
            Balance -= amount;
            transactions.Enqueue($"Withdrawal: {amount:F2} GEL");
            return true;
        }

        public Queue GetTransactions()
        {
            return (Queue)transactions.Clone();
        }
    }
}
