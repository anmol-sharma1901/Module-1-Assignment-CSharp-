using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Bank
{
    internal class CurrentAccount : Account
    {
        private const double minBalance = 1000;
        private const double serviceCharge = 200;

        public void CheckMinimumBalance()
        {
            if (balance < minBalance)
            {
                balance -= serviceCharge;
                Console.WriteLine("Service Charge Applied: " + serviceCharge);
            }
        }

        public void DisplayCurrentAccount()
        {
            Console.WriteLine("\n--- Current Account Details ---");
            DisplayAccountData();
            Console.WriteLine("Cheque Book Facility Available");
        }
    }
}
