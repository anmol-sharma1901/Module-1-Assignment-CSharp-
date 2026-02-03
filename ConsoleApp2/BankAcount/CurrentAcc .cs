using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.BankAcount
{
    internal class CurrentAcc : BankAccount
    {
     
        private const double minimumBalance = 1000;
        private const double penalty = 200;

        // (d) Withdraw
        public void Withdraw(double amount)
        {
            balance -= amount;
            CheckMinimumBalance();
        }

        // (e) Check minimum balance and  penalty
        public void CheckMinimumBalance()
        {
            if (balance < minimumBalance)
            {
                balance -= penalty;
                Console.WriteLine("Penalty Imposed: " + penalty);
            }
        }
    }
}
