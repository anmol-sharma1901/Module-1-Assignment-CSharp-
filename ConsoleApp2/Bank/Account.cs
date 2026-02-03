using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Bank
{
    internal class Account
    {
        protected string name;
        protected int accNo;
        protected double balance;

        public void ReadAccountData()
        {
            Console.Write("Enter Account Number: ");
            accNo = int.Parse(Console.ReadLine());

            Console.Write("Enter Name: ");
            name = Console.ReadLine();

            Console.Write("Enter Balance: ");
            balance = double.Parse(Console.ReadLine());
        }

        public void DisplayAccountData()
        {
            Console.WriteLine("Account Number: " + accNo);
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Balance: " + balance);
        }
    }
}
