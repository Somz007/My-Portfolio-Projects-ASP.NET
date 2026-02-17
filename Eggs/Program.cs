using System;

namespace Eggs
{
    class Eggs
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter number of eggs: ");
            int numberOfEggs = int.Parse(Console.ReadLine());
            EggsInDozens(numberOfEggs);
            Console.ReadLine();
        }
        static void EggsInDozens(int numberOfEggs)
        {
            int Dozen = numberOfEggs / 12;
            Console.WriteLine("{0} eggs will be {1} full dozen", numberOfEggs, Dozen);
            int remainingEggs = numberOfEggs % 12;
            if(remainingEggs != 0)
            {
                Console.WriteLine("(with {0} eggs that remain).", remainingEggs);
            }
            Console.WriteLine();
        }
    }
}
