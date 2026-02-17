using System;

namespace Divide
{
    class Program
    {
        static void dividing(double firstNumber, double secondNumber)
        {
            double divisionResult = firstNumber / secondNumber;
            Console.WriteLine("Division result: " + divisionResult);


            double reminder = firstNumber % secondNumber;
            Console.WriteLine("Reminder: " + reminder);
        }
        static void Main()
        {
            Console.Write("Enter First Number: ");
            double firstNumber = double.Parse(Console.ReadLine());


            Console.Write("Enter Second Number: ");
            double secondNumber = double.Parse(Console.ReadLine());
            Console.WriteLine();


            dividing(firstNumber, secondNumber);


            Console.ReadKey();
        }
    }
}