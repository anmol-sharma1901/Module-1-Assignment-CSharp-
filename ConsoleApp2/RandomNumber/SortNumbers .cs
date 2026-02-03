using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.RandomNumber
{
    internal class SortNumbers : RandomNumbers
    {
        public void ShowAscending()
        {
            Array.Sort(numbers);

            Console.WriteLine("\nNumbers in Ascending Order:");
            foreach (int n in numbers)
            {
                Console.Write(n + " ");
            }
        }
    }
}
