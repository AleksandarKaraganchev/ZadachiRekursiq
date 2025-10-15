using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zad1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter x: ");
            double x = double.Parse(Console.ReadLine());
            Console.Write("Enter n: ");
            int n = int.Parse(Console.ReadLine());
            double sum = SumPower(x, n);
            Console.WriteLine($"The sum is: n=|{n}|, sum =|{sum}|");
        }
        static double SumPower(double x, int n)
        {
            if (n == 0)
            {
                return 1;
            }
            return Math.Pow(x, n) + SumPower(x, n - 1);
        }
    }
}

