using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.RandomNumber
{
    internal class RandomNumbers
    {
        protected int[] numbers = new int[10];

        public void GenerateNumbers()
        {
            Random r = new Random();

            Console.WriteLine("Random Numbers:");
            for (int i = 0; i < 10; i++)
            {
                numbers[i] = r.Next(1, 100);
                Console.Write(numbers[i] + " ");
            }
            Console.WriteLine();
        }
    }
}
