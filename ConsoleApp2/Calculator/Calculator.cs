using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Calculator
{
    internal class Calculator
    {
        public static void PerformOperations()
        {
            Console.Write("Enter first number: ");
            double num1 = double.Parse(Console.ReadLine());

            Console.Write("Enter second number: ");
            double num2 = double.Parse(Console.ReadLine());

            Console.WriteLine("Addition: " + (num1 + num2));
            Console.WriteLine("Subtraction: " + (num1 - num2));
            Console.WriteLine("Multiplication: " + (num1 * num2));
            if (num2 != 0)
                Console.WriteLine("Division: " + (num1 / num2));
            else
                Console.WriteLine("Division: Cannot divide by zero");
        }
    }
}
