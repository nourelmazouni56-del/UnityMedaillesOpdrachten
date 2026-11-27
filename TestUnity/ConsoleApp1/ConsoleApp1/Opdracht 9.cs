using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Opdracht_9
    {
      

class Weapon
    {
        // Eigenschappen
        public string Name;
        public int Damage;

        // Constructor
        public Weapon(string name, int damage)
        {
            Name = name;
            Damage = damage;
        }

        // Methode
        public void ShowStats()
        {
            Console.WriteLine($"{Name} doet {Damage} damage.");
        }
    }

    class Program
    {
        static void Main()
        {
            // Object maken
            Weapon item = new Weapon("Goude prikker", 10);

            // Eigenschappen printen
            Console.WriteLine("Naam: " + item.Name);
            Console.WriteLine("Damage: " + item.Damage);

            // Methode aanroepen
            item.ShowStats();
        }
    }
}
}
