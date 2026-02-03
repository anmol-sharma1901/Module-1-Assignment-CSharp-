using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Interface
{
     class Rectangle : IShape
    {
         private double length;
        private double breadth;
        private double area;

        public void GetData()
        {
            Console.Write("Enter Length: ");
            length = double.Parse(Console.ReadLine());

            Console.Write("Enter Breadth: ");
            breadth = double.Parse(Console.ReadLine());
        }

        public void CalculateArea()
        {
            area = length * breadth;
        }

        public void DisplayArea()
        {
            Console.WriteLine("Area of Rectangle: " + area);
        }
    }
}
