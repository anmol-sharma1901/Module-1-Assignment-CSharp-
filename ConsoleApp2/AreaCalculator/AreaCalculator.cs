using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.AreaCalculator
{
    internal class AreaCalculator
    {
        public void Area()
        {
            Console.Write("Enter radius of circle: ");
            double r = double.Parse(Console.ReadLine());
            double area = Math.PI * r * r;
            Console.WriteLine("Area of Circle: " + area);
        }

        // Rectangle area
        public void Area(int dummy = 0) 
        {
            Console.Write("Enter length of rectangle: ");
            double l = double.Parse(Console.ReadLine());
            Console.Write("Enter breadth of rectangle: ");
            double b = double.Parse(Console.ReadLine());
            double area = l * b;
            Console.WriteLine("Area of Rectangle: " + area);
        }

        // Triangle area
        public void Area(double dummy1 = 0, double dummy2 = 0) 
        {
            Console.Write("Enter base of triangle: ");
            double baseTri = double.Parse(Console.ReadLine());
            Console.Write("Enter height of triangle: ");
            double heightTri = double.Parse(Console.ReadLine());
            double area = 0.5 * baseTri * heightTri;
            Console.WriteLine("Area of Triangle: " + area);
        }
    }
}
