
using System;
using System.Threading;

namespace GIK299_L2_Labbgrupp65;

class Program
{
    public static bool runTheProgram = true;

    static void Main(string[] args)
    {
        int initialInput;

        // Skapar ett analysobjekt som används av programmets meny.
        Månadsdata analys = new Månadsdata();

        Console.WriteLine("*** Välkommen till Disas Temperaturanalys! ***");

        while (runTheProgram)
        {
            Console.WriteLine("Vänligen välj vad du önskar göra:");
            Console.WriteLine("1: kör programmet och välj vilken information du önskar visas:");
            Console.WriteLine("2: Avsluta programmet");

            bool val = int.TryParse(Console.ReadLine(), out initialInput);

            if (val)
            {
                switch (initialInput)
                {
                    case 1:
                        Console.WriteLine("Vilken information önskar du få ut (välj bland nedanstående alternativ):");
                        Meny(analys);
                        break;

                    case 2:
                        Console.WriteLine("okej, tack & hej!");
                        runTheProgram = false;
                        break;

                    default:
                        Console.WriteLine("Du måste välja mellan 1 eller 2");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Du måste skriva in en siffra, 1 eller 2");
            }
        }
    }

    // Menyn får analysobjektet som argument.
    // Därför kan metoderna anropas via objektet: analys.Metod().
    static void Meny(Månadsdata analys)
    {
        int menyVal;
        bool runMenu = true;

        while (runMenu)
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("1: Få en lista över temperaturdata för varje dag i maj.");
            Console.WriteLine("2: Få medeltemperaturen för maj, för en överblick över månadens genomsnitt.");
            Console.WriteLine("3: Hitta den dag i maj som hade den högsta temperaturen, och veta vilken temperaturen var.");
            Console.WriteLine("4: Hitta den dag i maj som hade den lägsta temperaturen, och veta vilken temperaturen var.");
            Console.WriteLine("5: Få mediantemperaturen för maj, för att förstå temperaturfördelningen.");
            Console.WriteLine("6: Sortera temperaturerna i stigande eller fallande ordning, för att analysera variationerna.");
            Console.WriteLine("7: Filtrera temperaturdata så att bara de dagar då temperaturen överstiger ett angivet tröskelvärde visas.");
            Console.WriteLine("8: Mata in en dag i maj och få dagens temperatur samt temperaturen dagen före och dagen efter.");
            Console.WriteLine("9: Få den vanligast förekommande temperaturen i maj.");
            Console.WriteLine("10: Avsluta programmet");
            Console.WriteLine();

            bool tempVal = int.TryParse(Console.ReadLine(), out menyVal);

            if (tempVal)
            {
                   switch (menyVal)
                {
                    case 1:
                        analys.SkrivUtAlla();
                        Console.WriteLine("--------------------------------------");
                        break;

                    case 2:
                        double medelTemp = analys.BeraknaMedelTemp();
                        Console.WriteLine($"Medeltemperaturen för maj månad var: {medelTemp:f1}°C");
                        Console.WriteLine("--------------------------------------");
                        break;

                    case 3:
                        analys.SkrivUtHogstaTemp();
                        Console.WriteLine("---------------------------------------");
                        break;

                    case 4:
                        analys.SkrivUtLagstaTemp();
                        Console.WriteLine("----------------------------------------");
                        break;

                    case 5:
                        int median = analys.BeraknaMedianTemp();
                        Console.WriteLine($"Mediantemperaturen för maj var: {median}°C");
                        Console.WriteLine("----------------------------------------");
                        break;

                    case 6:
                        int[] sorteradeTemperaturer = analys.SorteraTemp();
                        Console.WriteLine("Här är listan, sorterad som du önskat:");
                        foreach (int temperatur in sorteradeTemperaturer)
                        {
                            Console.WriteLine($"{temperatur}°C");
                        }
                        break;

                    case 7:
                        analys.ValjOverstigandeDagar();
                        break;

                    case 8:
                        analys.BeforeandAfter();
                        break;

                    case 9:
                        analys.VanligasteTemp();
                        break;

                    case 10:
                        runMenu = false;
                        runTheProgram = false;
                        break;

                    default:
                        Console.WriteLine("Du måste välja en siffra mellan 1-10");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Fel inmatning, försök igen (med en siffra).");
            }

            Thread.Sleep(5000);
        }
    }
}
