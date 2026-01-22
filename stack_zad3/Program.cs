using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace stack_zad3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("How many numbers do you want to enter?");
            Console.Write("Enter n = ");
            int n = int.Parse(Console.ReadLine());

            Stack<int> nums = new Stack<int>();
            Stack<int> minNums = new Stack<int>();

            for (int i = 0; i < n; i++)
            {
                Console.Write("Enter num: ");
                int num = int.Parse(Console.ReadLine());
                nums.Push(num);

                if(minNums.Count == 0 || num <= minNums.Peek())
                {
                    minNums.Push(num);
                }
            }

            Console.WriteLine("Do you want to remove some numbers? (yes/no)");
            string answer = Console.ReadLine().ToLower();
            Console.WriteLine("======================================================");
            if (answer == "yes")
            {
                Console.WriteLine("How many numbers do you want to remove?");
                Console.Write("Enter m = ");
                int m = int.Parse(Console.ReadLine());
                if(m > nums.Count)
                {
                    Console.WriteLine("Invalid number entered! There are not that many numbers in the stack!!!");
                }
                while (m > 0)
                {
                    int numFoRem = nums.Pop();
                    if(numFoRem== minNums.Peek())
                    {
                        minNums.Pop();
                    }
                    m--;
                }
            }

            Console.WriteLine();

            Console.WriteLine("Here is the stack after removing the nums:");
            foreach (int i in nums)
            {
                Console.Write($"{i} ");
            }

            Console.WriteLine();

            Console.WriteLine("======================================================================");
            Console.WriteLine($"The smallest number in the stack is: {minNums.Peek()}");
        }
    }
}
