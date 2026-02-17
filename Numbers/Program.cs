using System;

namespace Numbers
{
    class Program
    {
        static void Main(string[] args)
        {
            int one = 30;
            int two = 25;

        //Use methods to pass intergers
            Sum(one, two);
            Different(one, two);     
        }
        //First method display one integer
        public static void Sum(int number1, int number2)
        {
            Console.WriteLine("The sum of the numbers is: ");
            Console.WriteLine(number1 + number2);
        }
        //Second method displays two integers multiplied by two
        public static void Different(int number1, int number2)
        {
            Console.WriteLine("The difference between numbers is ");
            Console.WriteLine(number1 - number2);
        }
    }
}
