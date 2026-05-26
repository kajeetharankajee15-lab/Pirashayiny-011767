

using System;
using System.Collections.Generic;

namespace bank_application
{
    public class BankAccount
    {
        // Account Details
        public string AccountHolderName = "";
        public string AccountNumber = "";

        public decimal Balance { get; set; }

        public List<Transaction> transactions { get; private set; }

        public BankAccount()
        {
            transactions = new List<Transaction>();
        }

        public void DisplayDetails()
        {
            Console.WriteLine("Account Holder Name: " + AccountHolderName);
            Console.WriteLine("Account Number: " + AccountNumber);
            Console.WriteLine("Current Balance: " + Balance);
        }

        public void Deposit(decimal depositAmount)
        {
            if (depositAmount > 0)
            {
                Balance += depositAmount;

                AddTransaction(
                    "Deposit",
                    depositAmount,
                    $"Deposited: {depositAmount}"
                );

                Console.WriteLine("Your Current Balance: " + Balance);
            }
            else
            {
                Console.WriteLine("Invalid amount");
            }
        }

        public bool Withdraw(decimal withdrawAmount)
        {
            if (withdrawAmount > 0 && Balance >= withdrawAmount)
            {
                Balance -= withdrawAmount;

                AddTransaction(
                    "Withdraw",
                    withdrawAmount,
                    $"Withdraw: {withdrawAmount}"
                );

                Console.WriteLine("Your Current Balance: " + Balance);

                return true;
            }
            else
            {
                Console.WriteLine("Invalid Amount");
                return false;
            }
        }

        public void ShowTransactionHistory()
        {
            if (transactions.Count == 0)
            {
                Console.WriteLine("No Transaction Yet.");
                return;
            }

            Console.WriteLine("TRANSACTION HISTORY");

            foreach (Transaction trans in transactions)
            {
                Console.WriteLine(trans);
            }
        }

        private void AddTransaction(string type, decimal amount, string message)
        {
            transactions.Add(new Transaction
            {
                Date = DateTime.Now,
                Type = type,
                Amount = amount,
                BalanceAfter = Balance,
                
            });
        }
    }
}