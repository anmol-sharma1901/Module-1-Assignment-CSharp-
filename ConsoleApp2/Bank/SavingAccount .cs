using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Bank
{
    internal class SavingAccount : Account
    {
        private double interest;

        public void CalculateInterest()
        {
            interest = balance * 0.05;  
            balance += interest;
        }

        public void Withdraw(double amount)
        {
            if (amount <= balance)
                balance -= amount;
            else
                Console.WriteLine("Insufficient Balance");
        }

        public void DisplaySavingAccount()
        {
            Console.WriteLine("\n--- Saving Account Details ---");
            DisplayAccountData();
            Console.WriteLine("Interest Added: " + interest);
        }
    }
}
