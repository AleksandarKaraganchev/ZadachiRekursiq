using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zad2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter x: ");
            double x = double.Parse(Console.ReadLine());
            Console.Write("Enter n: ");
            int n = int.Parse(Console.ReadLine());
            double sum = SumDividePower(x, n);
            Console.WriteLine($"The sum is: n=|{n}|, sum =|{sum}|");
        }
        static double SumDividePower(double x, int n)
        {
            if (n == 0)
            {
                return 1;
            }
            return 1 / Math.Pow(x, n) + SumDividePower(x, n - 1);

        }
    }
}
