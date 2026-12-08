using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter number of small rooms: ");
            int small = int.Parse(Console.ReadLine());

            Console.Write("Enter number of large rooms: ");
            int large = int.Parse(Console.ReadLine());

            double cost = (small * 25) + (large * 35);
            double tax = cost * 0.06;
            double total = cost + tax;

            Console.WriteLine("\nEstimate for carpet cleaning service");
            Console.WriteLine("Number of small carpets: " + small);
            Console.WriteLine("Number of large carpets: " + large);
            Console.WriteLine("===============================");
            Console.WriteLine("Price per small room: $25");
            Console.WriteLine("Price per large room: $35");
            Console.WriteLine("===============================");
            Console.WriteLine("Cost: $" + cost);
            Console.WriteLine("Tax: $" + tax);
            Console.WriteLine("===============================");
            Console.WriteLine("Total estimate: $" + total);
            Console.WriteLine("This estimate is valid for 30 days");
        }
    }
}
