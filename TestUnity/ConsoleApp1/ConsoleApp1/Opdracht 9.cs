using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class Opdracht_9
{
    public void Start()
    {
        Weapon item = new Weapon("Goude prikker", 10);

        // Eigenschappen printen
        Console.WriteLine("Naam: " + item.Name);
        Console.WriteLine("Damage: " + item.Damage);

        // Methode aanroepen
        item.ShowStats();
    }
}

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
