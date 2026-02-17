using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Working_with_Logical_Values
{
    class Program
    {
        static void Main(string[] args)
        {
            // Two logical (Boolean) variables
            bool thePrettiestGirlLovesMe = true;
            bool iAmHungry = false;

            // Use exclamation mark to negate logical value (to flip it from “yes” to “no” and back again)
            bool iAmNotHungry = !iAmHungry;

            // Output
            Console.WriteLine("She loves me: " + thePrettiestGirlLovesMe);
            Console.WriteLine("I am hungry: " + iAmHungry);
            Console.WriteLine("I am not hungry: " + iAmNotHungry);

            // Waiting for Enter
            Console.ReadLine();
        }
    }
}
