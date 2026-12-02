using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Opdracht_11
    {
        class Som
        {
            private int getal1;
            private int getal2;
            private char bewerking;

            public Som(int g1, int g2, char b)
            {
                getal1 = g1;
                getal2 = g2;
                bewerking = b;
            }

            public string GetVraag()
            {
                return $"{getal1} {bewerking} {getal2}";
            }

            public int GetAntwoord()
            {
                switch (bewerking)
                {
                    case '+':
                        return getal1 + getal2;
                    case '-':
                        return getal1 - getal2;
                    case '*':
                        return getal1 * getal2;
                    case '/':
                        return getal1 / getal2;
                    default:
                        return 0;
                }
            }

            public bool CheckAnswer(int antwoord)
            {
                return antwoord == GetAntwoord();
            }
        }

        class Program
        {
            static void Main()
            {
                Random random = new Random();
                int score = 0;

                for (int i = 1; i <= 5; i++)
                {
                    int g1 = random.Next(1, 11);
                    int g2 = random.Next(1, 11);

                    char[] bewerkingen = { '+', '-', '*', '/' };
                    char bewerking = bewerkingen[random.Next(0, 4)];

                    // Zorg dat delen altijd een heel getal oplevert
                    if (bewerking == '/')
                    {
                        g2 = random.Next(1, 11);
                        g1 = g2 * random.Next(1, 11);
                    }

                    Som som = new Som(g1, g2, bewerking);

                    Console.Write($"Som {i}: {som.GetVraag()} = ");

                    int antwoord;
                    while (!int.TryParse(Console.ReadLine(), out antwoord))
                    {
                        Console.Write("Voer een geldig getal in: ");
                    }

                    if (som.CheckAnswer(antwoord))
                    {
                        Console.WriteLine("Goed!");
                        score++;
                    }
                    else
                    {
                        Console.WriteLine($"Fout! Het juiste antwoord is {som.GetAntwoord()}");
                    }

                    Console.WriteLine();
                }

                Console.WriteLine($"Je score is {score}/5");

                if (score == 5)
                {
                    Console.WriteLine("Perfect! Geweldig gedaan!");
                }
                else if (score >= 4)
                {
                    Console.WriteLine("Goed gedaan!");
                }
                else if (score >= 2)
                {
                    Console.WriteLine("Niet slecht, blijf oefenen!");
                }
                else
                {
                    Console.WriteLine("Nog even oefenen!");
                }
            }
        }
    }
}
