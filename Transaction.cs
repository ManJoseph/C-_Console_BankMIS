using System;
using System.Collections.Generic;
using System.Text;

namespace BankingMIS
{
    public enum TransactionType { Deposit, Withdraw }
    public class Transaction
    {

        public DateTime Date { get; } = DateTime.Now;
        public TransactionType Type { get; }
        public decimal Amount { get; }
        public decimal BalanceAfter { get; }

        // This is just like a normal constructor
        public Transaction(TransactionType type, decimal amount, decimal balance)
        {
            Type = type;
            Amount = amount;
            BalanceAfter = balance;
        }
        public override string ToString()
        => $"{Date: yyyy-MM-dd HH:mm} | {Type,-8} | {Amount,10:N2} | Bal: {BalanceAfter}";
    }

    public interface IAccountOperations
    {
        void Deposit(decimal amount);
        void Withdraw(decimal amount);
        decimal GetBalance();
        IReadOnlyList<Transaction> GetTransactions(int count = 5);
    }

    public abstract class Account : IAccountOperations
    {
        public string AccountNumber { get; }
        public string Owner { get; }
        protected decimal Balance { get; private set; }

        private readonly List<Transaction> _transations = new List<Transaction>();

        protected Account(string accountNumber, string owner, decimal balance = 0)
        {
            AccountNumber = accountNumber;
            Owner = owner;
            Balance = balance;
        }
        public void Deposit(decimal amount)
        {
            Balance += amount;
            _transations.Add(new Transaction(TransactionType.Deposit, amount, Balance));
        }
        public abstract void Withdraw(decimal amount);

        protected void AddWithdraw(decimal amount)
        {
            Balance -= amount;
            _transations.Add(new Transaction(TransactionType.Withdraw, amount, Balance));
        }
        public decimal GetBalance() => Balance;
        public IReadOnlyList<Transaction> GetTransactions(int count = 5)
            => _transations.TakeLast(count).ToList();
    }

    public class SavingAccount : Account
    {
        public SavingAccount(string accountNumber, string owner, decimal balance = 0) : base(accountNumber, owner, balance)
        { }

        public override void Withdraw(decimal amount)
        {
            if (amount > Balance)
            {
                throw new InvalidOperationException("Insufficient");
            }
            AddWithdraw(amount);
        }
    }

    public class CurrentAccount : Account
    {
        public decimal OverridedraftLimit { get; }

        public CurrentAccount(string accountNumber, string owner, decimal balance = 0) : base(accountNumber, owner, balance)
        { }

        public override void Withdraw(decimal amount)
        {
            if (amount - OverridedraftLimit > Balance)
            {
                throw new InvalidOperationException("Insufficient");
            }
            AddWithdraw(amount);
        }
    }

    public class Bank
    {
        public readonly Dictionary<string, Account> _accoounts = new();
        public Account CreateSavings(string accNo, string owner, decimal initial = 0)
        {
            EnsureUnique(accNo);
            var acc = new SavingAccount(accNo, owner, initial);
            _accoounts[accNo] = acc;
            return acc;
        }

        public Account CreateCurrent(string accNo, string owner, decimal initial = 0)
        {
            EnsureUnique(accNo);
            var acc = new CurrentAccount(accNo, owner, initial);
            _accoounts[accNo] = acc;
            return acc;
        }
        private void EnsureUnique(string accNo)
        {
            if (_accoounts.ContainsKey(accNo))
            {
                throw new InvalidOperationException("Already exist");
            }
        }

        public Account GetAccount(string accNo)
        {
            if (!_accoounts.TryGetValue(accNo, out var acc))
                throw new InvalidOperationException("Not found");
            return acc;
        }
    }
}
