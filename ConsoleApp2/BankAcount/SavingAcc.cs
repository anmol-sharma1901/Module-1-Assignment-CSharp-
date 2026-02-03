using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.BankAcount
{
    internal class SavingAcc : BankAccount
    {
        private double interest;

        // (c) Compute and deposit interest
        public void AddInterest()
        {
            interest = balance * 0.05; // 5% interest
            balance += interest;
            Console.WriteLine("Interest Added: " + interest);
        }

        // (d) Withdraw
        public void Withdraw(double amount)
        {
            if (amount <= balance)
            {
                balance -= amount;
                Console.WriteLine("Withdrawn Amount: " + amount);
            }
            else
            {
                Console.WriteLine("Insufficient Balance");
            }
        }
    }
}
