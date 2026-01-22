using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stack_zad1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a word: ");
            string word = Console.ReadLine();

            Stack<char> letterBwds = new Stack<char>();

            foreach(char letter in word)
            {
                letterBwds.Push(letter);
            }

            Console.Write("Word backwards: ");
            while (letterBwds.Count > 0)
            {
                Console.Write($"{letterBwds.Pop()}");
            }

            Console.WriteLine();
        }
    }
}
