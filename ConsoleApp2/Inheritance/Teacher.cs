using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Inheritance
{
    internal class Teacher : Person
    
    {
        private decimal salary;

        public void ReadTeacherData()
        {
            ReadPersonData();

            Console.Write("Enter Salary: ");
            salary = decimal.Parse(Console.ReadLine());
        }

        public void DisplayTeacherData()
        {
            DisplayPersonData();
            Console.WriteLine("Salary: " + salary);
        }

    }
}
