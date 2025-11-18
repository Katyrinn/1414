using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Program
{
    class Player
    {
        public virtual void Attack()
        {
            Console.WriteLine("Атакую!");
        }
    }

    class Warrior : Player
    {
        public override void Attack()
        {
            Console.WriteLine("Рублю мечом!");
        }
    }

    class Archer : Player
    {
        public override void Attack()
        {
            Console.WriteLine("Стреляю из лука!");
        }
    }

    static void Main()
    {
        Player[] team = { new Warrior(), new Archer(), new Player() };
        foreach (var po in team) po.Attack();
        Console.ReadLine();
    }
}