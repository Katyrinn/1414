using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Program
{
    class Food
    {
        public virtual void Eat()
        {
            Console.WriteLine("Едим");
        }
    }

    class Pizza : Food
    {
        public override void Eat()
        {
            Console.WriteLine("Едим пиццу");
        }
    }

    class Burger : Food
    {
        public override void Eat()
        {
            Console.WriteLine("Едим бургер");
        }
    }

    static void Main()
    {
        Food[] lunch = { new Pizza(), new Burger(), new Food() };
        foreach (var f in lunch) f.Eat();
        Console.ReadLine();
    }
}