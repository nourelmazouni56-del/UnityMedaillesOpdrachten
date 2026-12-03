using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

internal class Opdracht_8
{
    public void Start()
    {
        Console.WriteLine("Game karakter speler1 naam");
        string Naam = Console.ReadLine();

        Console.WriteLine("Game karakter speler1 level");
        int level = int.Parse(Console.ReadLine());
        Console.WriteLine($"Hallo speler1! {Naam}, jij bent {level} 5!");

    }
}
class Persoon
{
    public string Naam;

    // Constructor
    public Persoon(string speler1)
    {
        Naam = speler1;
    }
}