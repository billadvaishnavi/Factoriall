using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Factoriall
{
    internal class Factoriall
    {
        static void Main(string[] args)
        {
            string input;

            while (true)
            {
                Console.Write("Enter number : ");
                input = Console.ReadLine();

                if (input == "q")
                    break;

                int num = int.Parse(input);
                int fact = 1;

                for (int i = 1; i <= num; i++)
                    fact *= i;

                Console.WriteLine("Factorial = " + fact);
            }
        }
    }
}
