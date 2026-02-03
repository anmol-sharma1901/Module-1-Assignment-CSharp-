using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Multilevel
{
    internal class Result : Test
    {
        private int totalMarks;

        public void CalculateTotal()
        {
            totalMarks = marks1 + marks2;
        }

        public void DisplayResult()
        {
            Console.WriteLine("\n--- Result Details ---");
            Console.WriteLine("Roll Number: " + rollNo);
            Console.WriteLine("Subject 1 Marks: " + marks1);
            Console.WriteLine("Subject 2 Marks: " + marks2);
            Console.WriteLine("Total Marks: " + totalMarks);
        }
    }
}
