using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.DictionaryExample
{
    internal class StudentDictionaryService
    {
        Dictionary<int, string> students = new Dictionary<int, string>();

        // Add student details
        public void AddStudents()
        {
            students.Add(101, "Anmol");
            students.Add(102, "Rahul");
            students.Add(103, "Priya");
            students.Add(104, "Neha");
            students.Add(105, "Amit");
        }

        // Display student details
        public void DisplayStudents()
        {
            Console.WriteLine("Roll No\tName");
            foreach (var student in students)
            {
                Console.WriteLine(student.Key + "\t" + student.Value);
            }
        }
    }
}
