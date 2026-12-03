using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

internal class Opdracht_3
{
    public void Start()
    {
        Console.Write("Wat is de temperatuur in graden Celsius? ");

        if (!int.TryParse(Console.ReadLine(), out int temperatuur)){
            return;
        }

        GeefWeerTip(temperatuur);

        Console.Write("\nWat is je leeftijd? ");

        if (!int.TryParse(Console.ReadLine(), out int leeftijd))
        {
            return;
        }

        ControleerLeeftijd(leeftijd);

        Console.ReadKey();
    }

    public void GeefWeerTip(int temperatuur)
    {
        if (temperatuur < 0)
        {
            Console.WriteLine("Tip: Trek een dikke winterjas aan.");
        }
        else if (temperatuur < 10)
        {
            Console.WriteLine("Tip: Doe een warme jas aan.");
        }
        else if (temperatuur < 20)
        {
            Console.WriteLine("Tip: Een vest of lichte jas is voldoende.");
        }
        else if (temperatuur < 30)
        {
            Console.WriteLine("Tip: Draag lichte kleding en drink voldoende water.");
        }
        else
        {
            Console.WriteLine("Tip: Zoek schaduw op en drink veel water.");
        }
    }

    public void ControleerLeeftijd(int leeftijd)
    {
        if (leeftijd >= 18)
        {
            Console.WriteLine("Je bent 18 jaar of ouder.");
            Console.WriteLine("Je mag stemmen.");
        }
        else
        {
            Console.WriteLine("Je bent jonger dan 18 jaar.");
            Console.WriteLine("Je mag niet stemmen.");
        }
    }
}