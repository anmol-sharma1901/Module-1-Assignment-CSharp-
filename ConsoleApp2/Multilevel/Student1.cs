using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Multilevel
{
    internal class Student1
    {
        protected int rollNo;

        public void ReadRollNo()
        {
            Console.Write("Enter Roll Number: ");
            rollNo = int.Parse(Console.ReadLine());
        }
    }
}
