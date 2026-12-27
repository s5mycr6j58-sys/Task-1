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
            const int estimateDays = 30;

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
            Console.WriteLine($"This estimate is valid for {estimateDays} days");
        }
    }
}
/*serch:
Standard Numeric Format Strings in C#
1) Why does the equation show $30.00?
The format specifier C means Currency. It formats a number as a money amount. The expression X + Y equals 30 because 10 + 20 = 30.
With the English (United States) culture, the C format adds the dollar sign and displays two digits after the decimal point, so the result is
$30.00. The format changes how the value is displayed, not the value itself. The currency symbol and decimal settings can depend on the
computer culture settings.
2) What is its benefit?
Numeric format specifiers make output clearer and easier to read. They can display values as currency, percentages, grouped numbers, or
fixed decimal places without manually building the formatted text. This is useful for prices, bills, reports, and user-friendly output.
3) Another example: N2 (Number format)
double price = 12345.678;
Console.WriteLine($"Price: {price:N2}");
Explanation: N means Number. It adds a thousands separator and shows 2 digits after the decimal point. Therefore, 12345.678 is
displayed as 12,345.68 (rounded for display).
Source: Microsoft Learn, “Standard numeric format strings” — learn.microsoft.com
*/










