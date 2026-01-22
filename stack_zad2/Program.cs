using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stack_zad2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter brackets: ");
            string brackets = Console.ReadLine();

            Stack<char> bracketCheck = new Stack<char>();
            bool isBracketsValid = true;

            for (int i = 0; i < brackets.Length; i++)
            {
                char bracket = brackets[i];
                if (bracket == '(' || bracket == '{' || bracket == '[')
                {
                    bracketCheck.Push(bracket);
                }
                else if (bracket == ')' || bracket == '}' || bracket == ']')
                {
                    if (bracketCheck.Count == 0)
                    {
                        isBracketsValid = false;
                        break;
                    }
                    char bracketIsAnOpening = bracketCheck.Pop();

                    if ((bracket == ')' && bracketIsAnOpening != '(') || (bracket == ']' && bracketIsAnOpening != '[') || (bracket == '}' && bracketIsAnOpening != '{'))
                    {
                        isBracketsValid = false;
                    }

                }
            }
            if (bracketCheck.Count != 0)
            {
                isBracketsValid = false;
            }

            if (isBracketsValid == true)
            {
                Console.WriteLine("The brackets are valid!");
            }
            else
            {
                Console.WriteLine("The brackets are NOT valid!");
            }
        }
    }
}
