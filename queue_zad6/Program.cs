using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace queue_zad6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("How many children are going to play: ");
            int num = int.Parse(Console.ReadLine());

            Queue<string> kidsPlaying = new Queue<string>();

            for (int i = 0; i < num; i++)
            {
                Console.Write("Enter the name of the kid: ");
                string name = Console.ReadLine();
                kidsPlaying.Enqueue(name);
            }

            Console.Write("Enter the number that when reached that kid is eliminated: ");
            int elimNum = int.Parse(Console.ReadLine());
            if (elimNum == 0 || elimNum > kidsPlaying.Count)
            {
                Console.WriteLine("Invalid number entered!!!");
            }

            while(kidsPlaying.Count > 1)
            {
                for (int i = 1;i < elimNum; i++)
                {
                    kidsPlaying.Enqueue(kidsPlaying.Dequeue());
                }
                kidsPlaying.Dequeue();
            }

            Console.WriteLine($"The winner is: {kidsPlaying.Peek()}");
        }
    }
}
