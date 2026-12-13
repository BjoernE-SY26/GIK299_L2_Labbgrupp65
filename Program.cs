namespace GIK299_L2_Labbgrupp65;

class Program
{
        public static bool runTheProgram = true;
    static void Main(string[] args)
    {
        int initialInput; 
        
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
                        Console.WriteLine("Vilken information önskar du få ut (väl bland nedanstående alternativ):");

                        Användaralternativ.Meny();
                        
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
        
        
        
        
        
        /* Lagt samtliga i den nya klassen, Användaralternativ
         
         Temperaturdata.SkrivUtAlla();

        double medelTemp = Temperaturdata.BeraknaMedelTemp();

        Console.WriteLine("--------------------------------------");
        
        Console.WriteLine($"Medeltemperaturen är: {medelTemp:f1}°C");

        Console.WriteLine("---------------------------------------");

        Temperaturdata.SkrivUtHogstaTemp();

        Console.WriteLine("---------------------------------------");
        
        Temperaturdata.SkrivUtLagstaTemp();

        Console.WriteLine("----------------------------------------");

        int median = Temperaturdata.BeraknaMedianTemp();
        Console.WriteLine($"Median temperaturen för Maj är: {median}°C");
*/
    }
}