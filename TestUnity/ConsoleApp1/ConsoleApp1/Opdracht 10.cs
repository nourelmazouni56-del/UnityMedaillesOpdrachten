using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Opdracht_10
    {
        class Program
        {
            static void Main()
            {
                Console.Write("Typ een woord: ");
                string woord = Console.ReadLine();

                // Omkeren van het woord
                char[] letters = woord.ToCharArray();
                Array.Reverse(letters);
                string omgekeerd = new string(letters);

                Console.WriteLine($"Omgekeerd: {omgekeerd}");

                // Hoofdletter-ongevoelige palindroomcontrole
                if (woord.Equals(omgekeerd, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Het is een palindroom!");
                }
                else
                {
                    Console.WriteLine("Het is geen palindroom.");
                }
            }
        }
    }
}
