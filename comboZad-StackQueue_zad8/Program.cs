using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Text;
using System.Threading.Tasks;

namespace comboZad_StackQueue_zad8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a word: ");
            string word = Console.ReadLine();
            bool isWordPal = true;

            Stack<char> stackFromWord = new Stack<char>();
            Queue<char> queueFromWord = new Queue<char>();

            foreach (char letter in word)
            {
                stackFromWord.Push(letter);
                queueFromWord.Enqueue(letter);
            }

            while (stackFromWord.Count > 0)
            {
                if(stackFromWord.Pop()!=queueFromWord.Dequeue())
                {
                    isWordPal = false;
                    break;
                }
            }

            if (isWordPal == true)
            {
                Console.WriteLine($"The word \"{word}\" is a palindrome!");
            }
            else
            {
                Console.WriteLine($"The word \"{word}\" is NOT a palindrome");
            }
        }
    }
}
