using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Soultions
{
    partial class Program
    {
        static void Exercise8()
        {
            Console.Write("Enter a number: ");
            int n = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"\nMultiplication table for {n}:");

            for (int i = 1; i <= 50; i++)
            {
                Console.WriteLine($"{n} x {i} = {n*i}");
            }

        }
    }
}
