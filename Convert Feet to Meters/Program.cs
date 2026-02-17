using System;
namespace TechStudyCSharp
{
    class Program
    {
        static void Main(string[] args)
        {
            double meter, feet;
            Console.WriteLine("Enter feet :");
            feet = Convert.ToInt32(Console.ReadLine());
            meter = feet / 3.2808399;
            Console.WriteLine("\nFeet in meter : " + meter);
            Console.ReadKey();
        }
    }
}
