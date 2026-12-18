using System.Runtime.InteropServices.JavaScript;

namespace GIK299_L2_Labbgrupp65;

public class Temperaturdata
{
    public int Temp { get; set; }
    public string Date { get; set; }
    public string Day { get; set; }




    public Temperaturdata(string day, string date, int temp)
    {
        Temp = temp;
        Date = date;
        Day = day;
    }

    public static void SkrivUtAlla()
    {

        {
            for (int i = 0; i < Månadsdata.TempDataMaj.Length; i++)

                Console.WriteLine(
                    $"{Månadsdata.TempDataMaj[i].Day} " +
                    $"{Månadsdata.TempDataMaj[i].Date} " +
                    $"{Månadsdata.TempDataMaj[i].Temp}°C");

        }
    }

    public static double BeraknaMedelTemp()
    {
        int summa = 0;

        foreach (Temperaturdata t in Månadsdata.TempDataMaj)
        {
            summa += t.Temp;

        }

        return (double)summa / Månadsdata.TempDataMaj.Length;



    }

    public static int SkrivUtHogstaTemp()
    {
        int hogstaTemp = Månadsdata.TempDataMaj[0].Temp;

        foreach (Temperaturdata t in Månadsdata.TempDataMaj)
        {
            if (t.Temp > hogstaTemp)
            {
                hogstaTemp = t.Temp;
            }
        }

        foreach (Temperaturdata t in Månadsdata.TempDataMaj)
        {
            if (t.Temp == hogstaTemp)
            {
                Console.WriteLine($"Högsta temperaturen var: {t.Day} {t.Date} {t.Temp}°C");
            }
        }

        return hogstaTemp;
    }

    public static int SkrivUtLagstaTemp()
    {
        int lagstaTemp = Månadsdata.TempDataMaj[0].Temp;

        foreach (var t in Månadsdata.TempDataMaj)
        {
            if (t.Temp < lagstaTemp)
            {
                lagstaTemp = t.Temp;
            }
        }

        foreach (Temperaturdata t in Månadsdata.TempDataMaj)
        {
            if (t.Temp == lagstaTemp)
            {
                Console.WriteLine($"Lägsta temperaturen var: {t.Day} {t.Date} {t.Temp}°C");
            }
        }

        return lagstaTemp;
    }


    public static int BeraknaMedianTemp()
    {
        int[] temperaturer = new int[Månadsdata.TempDataMaj.Length];

        for (int i = 0; i < Månadsdata.TempDataMaj.Length; i++)
        {
            temperaturer[i] = Månadsdata.TempDataMaj[i].Temp;

        }

        Array.Sort(temperaturer);

        return temperaturer[15];
    }


    public static int[] SorteraTemp()
    {
        bool case1 = true;
        int tempOrderChoice;
        int[]temperaturer = new int[Månadsdata.TempDataMaj.Length];
        Console.WriteLine("Välj ifall du vill ha temperaturerna i:");
        Console.WriteLine("1: stigande ordning");
        Console.WriteLine("2: fallande ordning");
        bool sorteradOrdning = int.TryParse(Console.ReadLine(), out tempOrderChoice);
        while (case1)
        {
            if (!sorteradOrdning)
            {
                Console.WriteLine("fel inmatning, du måste svara 1 eller 2");
                sorteradOrdning = int.TryParse(Console.ReadLine(), out tempOrderChoice);
            }
            else
            {
                case1 = false;
            }
        }
        while (sorteradOrdning)
        {


            for (int i = 0; i < Månadsdata.TempDataMaj.Length; i++)
            {
                temperaturer[i] = Månadsdata.TempDataMaj[i].Temp;
                // Array.Sort(temperaturer);
            }


            switch (tempOrderChoice)
            {
                case 1:
                    Array.Sort(temperaturer);
                    sorteradOrdning = false;
                    
                    break;


                case 2:
                    Array.Sort(temperaturer);
                    Array.Reverse(temperaturer);
                    sorteradOrdning = false;
                   
                    break;

                default:
                    Console.WriteLine("fel inmatning, du måste svara 1 eller 2");
                    sorteradOrdning = int.TryParse(Console.ReadLine(), out tempOrderChoice);
                    break;
            }
        } 
        return temperaturer;
    }

    public static void ValjOverstigandeDagar()
    {
        int chosenValue;
        bool run = true;

        while (run)
        {
            Console.WriteLine("Ange tröskelvärde:");

            if (int.TryParse(Console.ReadLine(), out chosenValue))
            {
                if (chosenValue >= 22 || chosenValue < 0)
                {
                    Console.WriteLine("Felaktigt värde, ange ett värde mellan 0 och 21.");
                }
                else
                {
                    for (int i = 0; i < Månadsdata.TempDataMaj.Length; i++)
                    {
                        if (chosenValue < Månadsdata.TempDataMaj[i].Temp)
                        {
                            Console.WriteLine($"{Månadsdata.TempDataMaj[i].Date}: {Månadsdata.TempDataMaj[i].Temp}°C");
                        }
                    }

                    run = false;
                }
            }
            else
            {
                Console.WriteLine("Fel, testa igen och ange ett nummer.");
            }
        }
    }
    

       /* foreach (var d in datum)
        {
            Console.WriteLine(d);
        }*/
    public static void BeforeandAfter(){
       int chosenValue;
       bool cases = true;
       bool lastTry = false;
       Console.WriteLine("välj ett datum i Maj för att få den dagens temperatur samt dagen innan och efter:");
       bool choice = int.TryParse(Console.ReadLine(), out chosenValue);

       while (cases)
       {
           //"case" 1
           if (!choice)
           {
               Console.WriteLine("Felaktigt värde, försök igen fast med siffror!");
               choice = int.TryParse(Console.ReadLine(), out chosenValue); 
           }
            //"case" 2
           while (choice)
           {
               cases = false;
               
               if (chosenValue < 1)
               {
                   Console.WriteLine("Du måste mata in ett värde mellan 1-31");
                   choice = int.TryParse(Console.ReadLine(), out chosenValue);
                   if (!choice)
                   {
                       Console.WriteLine("måste vara en siffra mellan 1-31!!");
                       choice = int.TryParse(Console.ReadLine(), out chosenValue);
                       
                   }
               }
               else if (chosenValue>31)
               {
                   while (!lastTry)
                   {
                       Console.WriteLine("Du måste mata in ett värde mellan 1-31");
                       choice = int.TryParse(Console.ReadLine(), out chosenValue);
                       if (!choice)
                       {
                           Console.WriteLine("måste vara en siffra mellan 1-31!!");
                           choice = int.TryParse(Console.ReadLine(), out chosenValue);
                           
                       }
                       else
                       {
                           Console.WriteLine("sefsefes");
                           lastTry = true;
                           break;
                       }
                       
                   }
               }
               else
               {
                   int index = chosenValue - 1;

                   if (index == 0)
                   {
                       Console.WriteLine("Dagen innan går ej att nå ty detta var i april");
                       Console.WriteLine($"Önskad dag: {Månadsdata.TempDataMaj[index].Date}, temp:{Månadsdata.TempDataMaj[index].Temp}°C");
                       Console.WriteLine($"Dagen efter:{Månadsdata.TempDataMaj[index+1].Date}, temp:{Månadsdata.TempDataMaj[index+1].Temp}°C");
                       break;
                   }
                   else if (index == 30)
                   {
                       Console.WriteLine($"Dagen innan: {Månadsdata.TempDataMaj[index-1].Date}, temp:{Månadsdata.TempDataMaj[index-1].Temp}°C");
                       Console.WriteLine($"Önskad dag: {Månadsdata.TempDataMaj[index].Date}, temp:{Månadsdata.TempDataMaj[index].Temp}°C");
                       Console.WriteLine("Dagen efter går ej att nås, ty detta är i juni");
                       break;
                   }
                   else
                   {
                       Console.WriteLine($"Dagen innan: {Månadsdata.TempDataMaj[index-1].Date}, temp:{Månadsdata.TempDataMaj[index-1].Temp}°C");
                       Console.WriteLine($"Önskad dag: {Månadsdata.TempDataMaj[index].Date}, temp:{Månadsdata.TempDataMaj[index].Temp}°C");
                       Console.WriteLine($"Dagen efter:{Månadsdata.TempDataMaj[index+1].Date}, temp:{Månadsdata.TempDataMaj[index+1].Temp}°C");
                       break;
                   
                       
                   }
               }
               
            
           }
           
       }
       
    }

    public static void VanligasteTemp()
    {

        int hogstaVarde = 0;
        int vanligastTemp = 0;

        foreach (Temperaturdata t in Månadsdata.TempDataMaj)
        {
            int vanligast = 0;
            foreach (Temperaturdata compareT in Månadsdata.TempDataMaj)
            {
                if (t.Temp == compareT.Temp)
                {
                    vanligast++;
                }

                if (hogstaVarde < vanligast)
                {
                    hogstaVarde = vanligast;
                    vanligastTemp = compareT.Temp;
                }
            }
        }
            Console.WriteLine($"Vanligaste temperaturen var {vanligastTemp}. Den uppmättes totalt: {hogstaVarde} dagar.");

        /*foreach (Temperaturdata t in Månadsdata.TempDataMaj)
        {
            if (t.Temp == vanligast)
            {
                Console.WriteLine($"Lägsta temperaturen var: {t.Day} {t.Date} {t.Temp}°C");
            }
        }

        return vanligast; */
    } 
    
}     
             

         
         
        
        
         
         

     
     
     
     
     





