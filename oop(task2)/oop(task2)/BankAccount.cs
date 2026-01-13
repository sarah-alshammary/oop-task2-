using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_task2_
{
    internal class BankAccount
    {
        private string AccountNumber;
        private string AccountHolderName;
        private double Balance;
        private string AccountType;
        private string BranchName;

        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                Console.WriteLine("Deposit successful.");
            }
            else
            {
                Console.WriteLine("Error: Invalid deposit amount.");
            }
        }

        public void Withdraw(double amount)
        {
            if (amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine("Withdrawal successful.");
            }
            else
            {
                Console.WriteLine("Error: Not enough balance.");
            }
        }

        public void DisplayInfo()
        {
            Console.WriteLine("Account Number: " + AccountNumber);
            Console.WriteLine("Account Holder: " + AccountHolderName);
            Console.WriteLine("Balance: " + Balance);
            Console.WriteLine("Account Type: " + AccountType);
            Console.WriteLine("Branch Name: " + BranchName);
        }




        public BankAccount(string accNum, string holderName, double bal, string type, string branch)
        {
            AccountNumber = accNum;
            AccountHolderName = holderName;
            AccountType = type;
            BranchName = branch;

            if (bal >= 0)
                Balance = bal;
            else
            {
                Console.WriteLine("Error: Balance cannot be negative.");
                Balance = 0;
            }

        }

        
        ~BankAccount()
        {
            Console.WriteLine("BankAccount object is destroyed.");
        }

        

        public void SetBalance(double bal)
        {
            if (bal >= 0)
                Balance = bal;
            else
                Console.WriteLine("Error: Balance cannot be negative.");
        }

        public double GetBalance()
        {
            return Balance;
        }

        public string GetAccountNumber()
        {
            return AccountNumber;
        }

        public string GetAccountHolderName()
        {
            return AccountHolderName;
        }

        public string GetAccountType()
        {
            return AccountType;
        }

        public string GetBranchName()
        {
            return BranchName;
        }

    }
}
