using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Employee
{

    class Employee
    {
        public string Name;
        public double Salary;
        public string Department;
    }

    class EmployeeManager
    {
        public Employee[] employees = new Employee[10];

        public void InputDetails()
        {
            for (int i = 0; i < 10; i++)
            {
                employees[i] = new Employee();
                Console.WriteLine($"Enter details for Employee {i + 1}:");

                Console.Write("Name: ");
                employees[i].Name = Console.ReadLine();

                Console.Write("Salary: ");
                employees[i].Salary = Convert.ToDouble(Console.ReadLine());

                Console.Write("Department: ");
                employees[i].Department = Console.ReadLine();

                Console.WriteLine();
            }
        }

        public void ShowHighestSalary()
        {
            int maxIndex = 0;
            for (int i = 1; i < 10; i++)
            {
                if (employees[i].Salary > employees[maxIndex].Salary)
                {
                    maxIndex = i;
                }
            }

            Console.WriteLine("Employee with highest salary:");
            Console.WriteLine("Name: " + employees[maxIndex].Name);
            Console.WriteLine("Department: " + employees[maxIndex].Department);
            Console.WriteLine("Salary: " + employees[maxIndex].Salary);
        }
    }

}
