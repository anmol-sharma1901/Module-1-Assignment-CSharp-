using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Multilevel
{
    internal class Test : Student1
    {
        protected int marks1, marks2;

        public void ReadMarks()
        {
            ReadRollNo();

            Console.Write("Enter Marks of Subject 1: ");
            marks1 = int.Parse(Console.ReadLine());

            Console.Write("Enter Marks of Subject 2: ");
            marks2 = int.Parse(Console.ReadLine());
        }
    }
}
