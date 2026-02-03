using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Inheritance
{
    internal class Students:Person
    {
        private float percentage;

        public void ReadStudentData()
        {
            ReadPersonData();

            Console.Write("Enter Percentage: ");
            percentage = float.Parse(Console.ReadLine());
        }

        public void DisplayStudentData()
        {
            DisplayPersonData();
            Console.WriteLine("Percentage: " + percentage);
        }
    }
}
