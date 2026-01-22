using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace queue_zad7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("How many documents do you want to print?");
            Console.Write("Number of docs. -> ");
            int numOfDocuments = int.Parse(Console.ReadLine());

            Queue<Documents> docsForPrint = new Queue<Documents>();

            Console.WriteLine();

            for(int i = 0; i < numOfDocuments; i++)
            {
                Console.WriteLine($"Enter document {i + 1} (enter it's name and the ammount of pages):");
                string[] info = Console.ReadLine().Split(' ').ToArray();
                string name = info[0];
                int pages = int.Parse(info[1]);
                Documents doc = new Documents(name, pages);
                Console.WriteLine("============================================================================");
                docsForPrint.Enqueue(doc);
            }

            Console.WriteLine("=================================================================================");
            while (docsForPrint.Count > 0)
            {
                Documents dfp = docsForPrint.Dequeue();
                Console.WriteLine($"{dfp.Name} is being printed now ({dfp.Pages} pages)");
                Console.WriteLine("-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-.-");
            }

        }
    }
}
