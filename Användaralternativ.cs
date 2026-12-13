namespace GIK299_L2_Labbgrupp65;

public class Användaralternativ
{
    public static void Meny()
    {
        int MenyVal;
        bool RunMenu = true;

        while (RunMenu)
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine(
                "1: Få en lista över temperaturdata för varje dag i maj.");
            Console.WriteLine(
                "2: Få medeltemperaturen för maj, för en överblick över månadens genomsnitt.");
            Console.WriteLine(
                "3: Hitta den dag i maj som hade den högsta temperaturen, och veta vilken temperaturen var.");
            Console.WriteLine(
                "4: Hitta den dag i maj som hade den lägsta temperaturen, och veta vilken temperaturen var.");
            Console.WriteLine(
                "5: Få mediantemperaturen för maj, för att förstå temperaturfördelningen.");
            Console.WriteLine(
                "6: Sortera temperaturerna i stigande eller fallande ordning, för att analysera variationerna.");
            Console.WriteLine(
                "7: filtrera temperaturdata så att bara de dagar då temperaturen överstiger ett angivet tröskelvärde visas.");
            Console.WriteLine(
                "8: mata in en dag i maj och få dagens temperatur samt temperaturen dagen före och dagen efter.");
            Console.WriteLine(
                "9: få den vanligast förekommande temperaturen i maj.");
            Console.WriteLine(
                "10: avsluta programmet");
            Console.WriteLine();

            bool tempVal = int.TryParse(Console.ReadLine(), out MenyVal);

            if (tempVal)
            {
                switch (MenyVal)
                {
                    case 1:
                        Temperaturdata.SkrivUtAlla();
                        Console.WriteLine("--------------------------------------");
                        break;
                    case 2:
                        double medelTemp = Temperaturdata.BeraknaMedelTemp();
                        Console.WriteLine($"Medeltemperaturen är: {medelTemp:f1}°C");
                        Console.WriteLine("--------------------------------------");
                        break;
                    case 3:
                        Temperaturdata.SkrivUtHogstaTemp();
                        Console.WriteLine("---------------------------------------");
                        break;
                    case 4:
                        Temperaturdata.SkrivUtLagstaTemp();
                        Console.WriteLine("----------------------------------------");
                        break;
                    case 5:
                        int median = Temperaturdata.BeraknaMedianTemp();
                        Console.WriteLine($"Median temperaturen för Maj är: {median}°C");
                        Console.WriteLine("----------------------------------------");

                        break;
                    case 6:
                        int[] sorteradeTemperaturer = Temperaturdata.SorteraTemp();
                        Console.WriteLine($"här är listan, sorterad från lägst till högst:");
                        foreach (int t in sorteradeTemperaturer)
                        {
                            Console.WriteLine($"{t}°C");
                        }
                        break;
                    case 7:
                        Console.WriteLine("Under uppbyggnad...");
                        break;
                    case 8:
                        Console.WriteLine("Under uppbyggnad...");

                        break;
                    case 9:
                        Console.WriteLine("Under uppbyggnad...");

                        break;
                    case 10:
                        RunMenu = false;
                        Program.runTheProgram = false;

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
        }

    }
}