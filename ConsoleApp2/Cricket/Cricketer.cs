using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Cricket
{
    internal class Cricketer
    {
        protected string name;
        protected int matches;

        public void InputCricketerData()
        {
            Console.Write("Enter Cricketer Name: ");
            name = Console.ReadLine();

            Console.Write("Enter Number of Matches: ");
            matches = int.Parse(Console.ReadLine());
        }
    }
}
