using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.StringExample
{
    internal class StringUtility
    {
        public static void ReplaceCharAndExplain()
        {
            // Replace specific character from string
            string text = "programming";
            char oldChar = 'm';
            char newChar = 'n';

            string result = text.Replace(oldChar, newChar);

            Console.WriteLine("Original String: " + text);
            Console.WriteLine("Modified String: " + result);
        }
    }
}
