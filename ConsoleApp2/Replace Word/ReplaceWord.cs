using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2.Replace_Word
{
    internal class ReplaceWord
    {
        public void Replace()
        {
            string original = "I love C# programming.";

            string oldWord = "C#";
            string newWord = "Java";
            string updated = original.Replace(oldWord, newWord);
            Console.WriteLine("Original String: " + original);
            Console.WriteLine("Updated String: " + updated);
        }
    }
}
