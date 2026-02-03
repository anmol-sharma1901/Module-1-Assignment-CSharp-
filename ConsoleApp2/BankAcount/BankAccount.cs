using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.BankAcount
{
    internal class BankAccount
    {
        protected string customerName;
        protected int accountNumber;
        protected string accountType;
        protected double balance;

        public void ReadAccountDetails()
        {
            Console.Write("Enter Customer Name: ");
            customerName = Console.ReadLine();

            Console.Write("Enter Account Number: ");
            accountNumber = int.Parse(Console.ReadLine());

            Console.Write("Enter Account Type: ");
            accountType = Console.ReadLine();

            Console.Write("Enter Initial Balance: ");
            balance = double.Parse(Console.ReadLine());
        }

        // (a) Deposit
        public void Deposit(double amount)
        {
            balance += amount;
            Console.WriteLine("Amount Deposited: " + amount);
        }

        // (b) Display Balance
        public void ShowBalance()
        {
            Console.WriteLine("Current Balance: " + balance);
        }
    }
}
