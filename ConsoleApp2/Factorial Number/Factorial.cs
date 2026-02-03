using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Factorial_Number
{
    internal class Factorial
    {
        public static void FactorialOfNumber()
        {
            Console.Write("Enter a number: ");
            int n = int.Parse(Console.ReadLine());

            long fact = 1;
            for (int i = 1; i <= n; i++)
            {
                fact *= i;
            }

            Console.WriteLine("Factorial of {0} is: {1}", n, fact);
        }

    }
}
