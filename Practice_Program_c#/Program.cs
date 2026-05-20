using System;
using System.Collections.Generic;

namespace LearnLists
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount adam = new BankAccount();

            adam.AccountNumber = "1000A";
            adam.Balance = 1000.00m;

            adam.Deposit(2000.00m);
            adam.Deposit(1000.00m);

            adam.PrintStatement();

            Console.ReadKey();
        }
    }

    public class BankAccount
    {
        public string AccountNumber;
        public decimal Balance;

        List<Transaction> Transactions = new List<Transaction>();

        public void Deposit(decimal amount)
        {
            Balance = Balance + amount;

            Transaction t = new Transaction
            {
                TransactionType = "Deposit",
                Amount = amount,
                BalanceAfterTransaction = Balance,
                Date = DateTime.Now
            };

            Transactions.Add(t);
        }

        public void PrintStatement()
        {
            foreach (var t in Transactions)
            {
                Console.WriteLine(
                    $"{t.TransactionType}  " +
                    $"{t.Amount:C}  " +
                    $"{t.BalanceAfterTransaction:C}  " +
                    $"{t.Date}"
                );
            }
        }
    }

    public class Transaction
    {
        public int TransactionID;

        public string TransactionType;

        public decimal Amount;

        public decimal BalanceAfterTransaction;

        public DateTime Date;
    }
}