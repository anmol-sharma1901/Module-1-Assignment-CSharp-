using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Module1
    {
        public static void ImplicitExplicit()
        {
            int a = 10;

            // Implicit conversion (int → double)
            double b = a;
            Console.WriteLine("Implicit conversion: " + b);

            double x = 12.5;

            // Explicit conversion (double → int)
            int y = (int)x;
            Console.WriteLine("Explicit conversion: " + y);
        }
        public static void SortString()
        {
            Console.Write("Enter a string: ");
            string input = Console.ReadLine();

            char[] chars = input.ToCharArray();
            Array.Sort(chars);        // Sorts in ascending order
            Array.Reverse(chars);     // Converts to descending order

            string result = new string(chars);
            Console.WriteLine("String in descending order: " + result);
        }
        public static void Series()
        {
            int n = 6;

            // 1 + 4 + 9 + 16 + 25 + ...
            Console.WriteLine("Series 1: Squares");
            for (int i = 1; i <= n; i++)
            {
                Console.Write((i * i) + " ");
            }

            Console.WriteLine("\n");

            // 1 + 1 + 2 + 3 + 5 + 8 + ...
            Console.WriteLine("Series 2: Fibonacci");
            int a = 1, b = 1;
            Console.Write(a + " " + b + " ");
            for (int i = 3; i <= n; i++)
            {
                int c = a + b;
                Console.Write(c + " ");
                a = b;
                b = c;
            }

            Console.WriteLine("\n");

            // 1 + 5 + 14 + 30 + 55 + ...
            Console.WriteLine("Series 3: Pattern series");
            for (int i = 1; i <= n; i++)
            {
                int term = i * i * (i + 1) / 2;
                Console.Write(term + " ");
            }
        }
        public static void Pattern1()
        {
            {
                int rows = 5;

                for (int i = 1; i <= rows; i++)
                {
                   
                    char symbol = (i % 2 == 1) ? '*' : '#';

                    for (int j = 1; j <= i; j++)
                    {
                        Console.Write(symbol + " ");
                    }
                    Console.WriteLine();
                }

            }
        }
        public static void Pattern2()
        {

            int rows = 4;

            for (int i = 1; i <= rows; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    if (j % 2 == 1)
                        Console.Write("* ");
                    else
                        Console.Write("# ");
                }
                Console.WriteLine();
            }
        }
        public static void Pattern3()
        {
            int rows = 5;

            for (int i = 1; i <= rows; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write("* ");
                }
                Console.WriteLine();
            }
        }
        public static void Pattern4()
        {
            int rows = 5;

            for (int i = 1; i <= rows; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(i + " ");
                }
                Console.WriteLine();
            }
        }
        public static void Pattern5()
        {
            int rows = 5;

            for (int i = 1; i <= rows; i++)
            {
                for (int j = 1; j <= i; j++)
                {
                    Console.Write(j + " ");
                }
                Console.WriteLine();
            }
        }
    }




}
