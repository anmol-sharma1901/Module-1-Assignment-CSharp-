using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.PrivateVariableAcces
{
    internal class Class1
    {
        // private variables
        private string name;
        private int age;

        // public method to set values
        public void SetData(string n, int a)
        {
            name = n;
            age = a;
        }

        // public method to get /display values
        public void GetData()
        {
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Age: " + age);
        }
    }
}
