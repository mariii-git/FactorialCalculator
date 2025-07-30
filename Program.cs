using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factorial
{
    internal class Program
    {
        static long factorial(int n)
        {
            if (n <= 1)
                return 1;
            return n * factorial(n - 1);
        }
        static void Main(string[] args)
        {
            int[] numbers = new int[6];
            for (int i = 0; i < 6; i++)
            {
                Console.Write($"adad {i + 1} ra vared konid : ");
                numbers[i] = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("factorial adad vared shode : ");
            for (int i = 0; i < 6; i++)
            {
                Console.WriteLine($" factorial {numbers[i]} = {factorial(numbers[i])}  ");
            }
        }
    }
}
