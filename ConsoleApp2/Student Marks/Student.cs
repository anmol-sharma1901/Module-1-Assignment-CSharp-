using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Student_Marks
{
    internal class Student
    {
    public int Subject1, Subject2, Subject3;

        // Method to input marks
        public void GetMarks()
        {
            Console.Write("Enter marks for Subject 1: ");
            Subject1 = int.Parse(Console.ReadLine());

            Console.Write("Enter marks for Subject 2: ");
            Subject2 = int.Parse(Console.ReadLine());

            Console.Write("Enter marks for Subject 3: ");
            Subject3 = int.Parse(Console.ReadLine());
        }

        // Method to calculate sum
        public int CalculateSum()
        {
            return Subject1 + Subject2 + Subject3;
        }

        // Method to calculate average
        public double CalculateAverage()
        {
            return CalculateSum() / 3.0;
        }

        // Method to display results
        public void DisplayResults()
        {
            Console.WriteLine("Sum of marks: " + CalculateSum());
            Console.WriteLine("Average marks: " + CalculateAverage());
        }
    }
}

