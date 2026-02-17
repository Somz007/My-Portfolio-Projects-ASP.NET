using System;

namespace ConsoleAppException
{
    class Program
    {
        static void Main(string[] args)
        {
            int num1 = 25,
                num2 = 0;

            Division(num1, num2);
            Console.ReadKey();
        }
        public static void Division(int num1, int num2)
        {
            int result = 0;
            try
            {
                result = num1 / num2;
                Console.WriteLine($"{num1}/{num2} = {result}");
            }
            catch (Exception)
            {
                Console.WriteLine("The divisor is zero");
            }
        }
    }
}
