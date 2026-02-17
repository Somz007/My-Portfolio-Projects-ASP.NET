using System;

namespace _17March
{
    class Vehcile
    {
        static void Main(string[] args)
        {
            Vehcile vehcile1 = new Vehcile("BMW", 2016, 10242, "petrol", 1.6, 4);
            Console.WriteLine(vehcile1.BuildString());
        }
    }
}
