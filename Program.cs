namespace GIK299_L2_Labbgrupp65;

class Program
{
        public static bool RunTheProgram = true;
    static void Main(string[] args)
    {
        int initialInput;
        Månadsdata utrakningar = new Månadsdata();
        
        
        Console.WriteLine("*** Välkommen till Disas Temperaturanalys! ***");

        while (RunTheProgram)
        {
            Console.WriteLine("Vänligen välj vad du önskar göra:");
            Console.WriteLine("\t1: kör programmet och välj vilken information du önskar visas:");
            Console.WriteLine("\t2: Avsluta programmet");
            bool val = int.TryParse(Console.ReadLine(), out initialInput);

            if (val)
            {
                switch (initialInput)
                {
                    case 1:
                        Console.WriteLine("Vilken information önskar du få ut (väl bland nedanstående alternativ):");

                        Meny(utrakningar);
                        
                        break;
                    case 2:

                        Console.WriteLine("okej, tack & hej!");
                        RunTheProgram = false;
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
        
        static void Meny(Månadsdata utrakningar)
    {
        int menyVal;
        bool runMenu = true;

        while (runMenu)
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine(
                "\t1: Få en lista över temperaturdata för varje dag i maj.");
            Console.WriteLine(
                "\t2: Få medeltemperaturen för maj, för en överblick över månadens genomsnitt.");
            Console.WriteLine(
                "\t3: Hitta den dag i maj som hade den högsta temperaturen, och veta vilken temperaturen var.");
            Console.WriteLine(
                "\t4: Hitta den dag i maj som hade den lägsta temperaturen, och veta vilken temperaturen var.");
            Console.WriteLine(
                "\t5: Få mediantemperaturen för maj, för att förstå temperaturfördelningen.");
            Console.WriteLine(
                "\t6: Sortera temperaturerna i stigande eller fallande ordning, för att analysera variationerna.");
            Console.WriteLine(
                "\t7: filtrera temperaturdata så att bara de dagar då temperaturen överstiger ett angivet tröskelvärde visas.");
            Console.WriteLine(
                "\t8: mata in en dag i maj och få dagens temperatur samt temperaturen dagen före och dagen efter.");
            Console.WriteLine(
                "\t9: få den vanligast förekommande temperaturen i maj.");
            Console.WriteLine(
                "\t10: avsluta programmet");
            Console.WriteLine();

            bool tempVal = int.TryParse(Console.ReadLine(), out menyVal);

            if (tempVal)
            {
                switch (menyVal)
                {
                    case 1:
                        utrakningar.SkrivUtAlla();
                        Console.WriteLine("--------------------------------------");
                        break;
                    case 2:
                        double medelTemp = utrakningar.BeraknaMedelTemp();
                        Console.WriteLine($"Medeltemperaturen för Maj månad var: {medelTemp:F1}°C");
                        Console.WriteLine("--------------------------------------");
                        break;
                    case 3:
                        utrakningar.SkrivUtHogstaTemp();
                        Console.WriteLine("---------------------------------------");
                        break;
                    case 4:
                        utrakningar.SkrivUtLagstaTemp();
                        Console.WriteLine("----------------------------------------");
                        break;
                    case 5:
                        int median = utrakningar.BeraknaMedianTemp();
                        Console.WriteLine($"Mediantemperaturen för Maj var: {median}°C");
                        Console.WriteLine("----------------------------------------");

                        break;
                    case 6:
                        int[] sorteradeTemperaturer = utrakningar.SorteraTemp();
                        Console.WriteLine($"här är listan, sorterad som du önskat:");
                        foreach (int t in sorteradeTemperaturer)
                        {
                            Console.WriteLine($"{t}°C");
                        }
                        break;
                    case 7:
                        utrakningar.ValjOverstigandeDagar();
                        break;
                    case 8:
                        utrakningar.BeforeandAfter();

                        break;
                    case 9:
                        utrakningar.VanligasteTemp();

                        break;
                    case 10:
                        runMenu = false;
                        Program.RunTheProgram = false;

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
}