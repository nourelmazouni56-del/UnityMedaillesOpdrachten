using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Opdracht_6
    {
        
        class Program
        {
            static void Main()
            {
                Random random = new Random();
                int geheimGetal = random.Next(1, 11); // Getal tussen 1 en 10

                Console.WriteLine("Raad het getal tussen 1 en 10:");

                while (true)
                {
                    int gok = Convert.ToInt32(Console.ReadLine());

                    if (gok == geheimGetal)
                    {
                        Console.WriteLine("Gefeliciteerd! Je hebt het juiste getal geraden!");
                        break; // Programma stopt
                    }
                    else
                    {
                        Console.WriteLine("Fout, probeer opnieuw.");
                    }
                }
            }
        }
    }
    }

