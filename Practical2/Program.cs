using System;

namespace Practical2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("How old are you??");
            string age = Console.ReadLine();
            int numAge = int.Parse(age);

            if (numAge < 10)
            {
                Console.WriteLine("You are small");
            }
            else if (numAge < 18)
            {
                Console.WriteLine("You can have a GF/BF");
            }
            else
            {
                Console.WriteLine("You can have kids now");
            }
        }
    }
}