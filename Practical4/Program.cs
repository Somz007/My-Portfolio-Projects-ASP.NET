using System;

namespace Practical4
{
    class Dog
    {
        public String breed;
        public String name;

        public void bark()
        {
            Console.WriteLine("Wooof");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Dog firstDog = new Dog();
            firstDog.breed = "Pitbull";
            firstDog.name = "Odin";

            Dog secondDog = new Dog();
            secondDog.breed = "Pitbull";
            secondDog.name = "Freya";

            firstDog.bark();
            secondDog.bark();

            Console.WriteLine("{0} and {1} says hi. Their breed is {2}",firstDog.name,secondDog.name,secondDog.breed);

        }
    }
}
