using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Opdracht_7
    {
        static void Main()
        {
            Random random = new Random(); // Genereerd random nummers

            int[] aantallen = new int[6];

            for (int i = 0; i < 100; i++)
            {
                int worp = random.Next(1, 7); // Getal van 1 t/m 6
                aantallen[worp - 1]++;
            }
            Console.WriteLine("Resultaten van 100 worpen:");

            for (int i = 0; i < 6; i++)
            {
                Console.WriteLine($"Getal {i + 1}: {aantallen[i]} keer");
            }
        }
    }
}
    

