using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace queue_zad5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter clients's names (enter stop to not enter anymore)");
            string name = "";
            Queue<string> clients = new Queue<string>();

            bool stopEntering = false;

            while (stopEntering == false)
            {
                name = Console.ReadLine();
                Console.WriteLine("-.-.-.-.-.-.-.-.-.-.");
                if (name != "stop")
                {
                    clients.Enqueue(name);
                }
                else
                {
                    stopEntering = true;
                }
            }

            Console.WriteLine("=============================================================================");

            while (clients.Count > 0)
            {
                Console.WriteLine($"{clients.Dequeue()} served");
            }
        }
    }
}
