using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ConsoleApp2.Cricket
{
    internal class Batsman : Cricketer
    {
        private int totalRuns;
        private float averageRuns;
        private int bestPerformance;

        // Input data
        public void InputData()
        {
            InputCricketerData();

            Console.Write("Enter Total Runs: ");
            totalRuns = int.Parse(Console.ReadLine());

            Console.Write("Enter Best Performance: ");
            bestPerformance = int.Parse(Console.ReadLine());
        }

        // Calculate average runs
        public void CalculateAverage()
        {
            if (matches > 0)
                averageRuns = (float)totalRuns / matches;
            else
                averageRuns = 0;
        }

        // Display data
        public void DisplayData()
        {
            Console.WriteLine("\n--- Batsman Details ---");
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Matches: " + matches);
            Console.WriteLine("Total Runs: " + totalRuns);
            Console.WriteLine("Average Runs: " + averageRuns);
            Console.WriteLine("Best Performance: " + bestPerformance);
        }
    }
}
