using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Numeric_Calculations_2
{
    class Program
    {
        static void Main(string[] args)
        {
            // Multiplication has greater priority
            Console.WriteLine(1 + 2 * 3);

            // Forcing priority using parentheses
            Console.WriteLine((1 + 2) * 3);

            // Waiting for Enter
            Console.ReadLine();
        }
    }
}
