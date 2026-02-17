using System;

namespace Practical3
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = 2;
            string something = "my friend";

            switch (a % 2)
            {

                case 0:
                    Console.WriteLine("{0} {1} is an even number", a, something);
                    break;

                case 1:
                    Console.WriteLine("{0} is an odd number", a);
                    break;
            }
        }
    }
}