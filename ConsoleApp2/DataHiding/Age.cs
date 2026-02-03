using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.DataHiding
{
    internal class Age
    {
        private int age = 21;

        public void ShowAge()
        {
            Console.WriteLine("Person Age: " + age);
        }

    }
}
