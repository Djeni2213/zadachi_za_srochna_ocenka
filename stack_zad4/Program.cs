using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stack_zad4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter text");
            string words = "";
            bool isUndoFound = false;

            Stack<string> text = new Stack<string>();

            while (isUndoFound == false)
            {
                words = Console.ReadLine().ToLower();
                text.Push(words);
                if (words.Contains("undo"))
                {
                    isUndoFound = true;
                }
            }

            if (words == "undo")
            {
                text.Pop();
            }
            if (isUndoFound == true)
            {
                text.Pop();
            }


            Console.WriteLine("============================================================");
            foreach (string word in text)
            {
                Console.WriteLine($"{word} ");
            }


        }
    }
}
