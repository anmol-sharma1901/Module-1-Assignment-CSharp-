using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.PreventInstantiation
{
    internal class Utility
    {

        // Static method
        public static void ShowMessage()
        {
            Console.WriteLine("Class cannot be instantiated.");
        }
    }
}
