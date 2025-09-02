using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sumofdigitsn
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //sum of digits of n
            //Console.WriteLine("Enter a number:");
            //int n = Convert.ToInt32(Console.ReadLine());
            //int sum = 0, r;
            //while (n > 0)
            //{
            //    r = n % 10;
            //    sum = sum + r;
            //    n = n / 10;
            //}
            //Console.WriteLine("Sum of digits is: " + sum);
            //wap to reverse a number
            Console.WriteLine("Enter a number to reverse:");
            int num = Convert.ToInt32(Console.ReadLine());
            int reversed = 0,r;
            while (num > 0)
            {
                r = num % 10;
                reversed = reversed * 10 + r;
                num = num / 10;
            }
            Console.WriteLine("Reversed number is: " + reversed);
            

        }
    }
}
