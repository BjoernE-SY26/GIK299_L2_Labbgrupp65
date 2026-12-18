namespace GIK299_L2_Labbgrupp65;

public class Månadsdata
{
    
    
    // Vi har valt att manuellt lägga in dagarnas temperaturer för att lättare kunna överblickade de resultat vi 
    //  får i tjärnuppgifterna, samt för att lätt kunna hålla koll på vår data vid testkörningar.
    public Temperaturdata[] TempDataMaj { get; } =
    {
        new Temperaturdata("måndag", "1/5", 18),
        new Temperaturdata("tisdag", "2/5", 20),
        new Temperaturdata("onsdag", "3/5", 3),
        new Temperaturdata("torsdag", "4/5", 5),
        new Temperaturdata("fredag", "5/5", 22),
        new Temperaturdata("lördag", "6/5", 14),
        new Temperaturdata("söndag", "7/5", 15),
        new Temperaturdata("måndag", "8/5", 13),
        new Temperaturdata("tisdag", "9/5", 4),
        new Temperaturdata("onsdag", "10/5", 3),
        new Temperaturdata("torsdag", "11/5", 5),
        new Temperaturdata("fredag", "12/5", 2),
        new Temperaturdata("lördag", "13/5", 22),
        new Temperaturdata("söndag", "14/5", 9),
        new Temperaturdata("måndag", "15/5", 8),
        new Temperaturdata("tisdag", "16/5", 8),
        new Temperaturdata("onsdag", "17/5", 4),
        new Temperaturdata("torsdag", "18/5", 6),
        new Temperaturdata("fredag", "19/5", 13),
        new Temperaturdata("lördag", "20/5", 2),
        new Temperaturdata("söndag", "21/5", 15),
        new Temperaturdata("måndag", "22/5", 18),
        new Temperaturdata("tisdag", "23/5", 17),
        new Temperaturdata("onsdag", "24/5", 6),
        new Temperaturdata("torsdag", "25/5", 0),
        new Temperaturdata("fredag", "26/5", 4),
        new Temperaturdata("lördag", "27/5", 5),
        new Temperaturdata("söndag", "28/5", 8),
        new Temperaturdata("måndag", "29/5", 11),
        new Temperaturdata("tisdag", "30/5", 12),
        new Temperaturdata("onsdag", "31/5", 5),
        
    };
    
    //Vår metod för att skriva ut alla datum
     public void SkrivUtAlla()
    {

        {
            for (int i = 0; i < TempDataMaj.Length; i++)

                Console.WriteLine(
                    $"{TempDataMaj[i].Day} " +
                    $"{TempDataMaj[i].Date} " +
                    $"{TempDataMaj[i].Temp}°C");

        }
    }
//Beräknar medeltempen genom att iterera listan, beräkna infon och dela med längden av arrayen
    public double BeraknaMedelTemp()
    {
        int summa = 0;

        foreach (Temperaturdata t in TempDataMaj)
        {
            summa += t.Temp;

        }

        return (double)summa / TempDataMaj.Length;



    }
//beräknar högsta temp genom att jämföra, spara och/eller skriva över det högsta värdet allteftersom arrayen loopas igenom.
    public int SkrivUtHogstaTemp()
    {
        int hogstaTemp = TempDataMaj[0].Temp;

        foreach (Temperaturdata t in TempDataMaj)
        {
            if (t.Temp > hogstaTemp)
            {
                hogstaTemp = t.Temp;
            }
        }

        foreach (Temperaturdata t in TempDataMaj)
        {
            if (t.Temp == hogstaTemp)
            {
                Console.WriteLine($"Högsta temperaturen var: {t.Day} {t.Date} {t.Temp}°C");
            }
        }

        return hogstaTemp;
    }

//beräknar högsta temp genom att jämföra, spara och/eller skriva över det lägsta värdet allteftersom arrayen loopas igenom.
    public int SkrivUtLagstaTemp()
    {
        int lagstaTemp = TempDataMaj[0].Temp;

        foreach (var t in TempDataMaj)
        {
            if (t.Temp < lagstaTemp)
            {
                lagstaTemp = t.Temp;
            }
        }

        foreach (Temperaturdata t in TempDataMaj)
        {
            if (t.Temp == lagstaTemp)
            {
                Console.WriteLine($"Lägsta temperaturen var: {t.Day} {t.Date} {t.Temp}°C");
            }
        }

        return lagstaTemp;
    }


    //Sorterar arrayen och tar medianvärdet av arrayens längd
    public int BeraknaMedianTemp()
    {
        int[] temperaturer = new int[TempDataMaj.Length];

        for (int i = 0; i < TempDataMaj.Length; i++)
        {
            temperaturer[i] = TempDataMaj[i].Temp;

        }

        Array.Sort(temperaturer);

        return temperaturer[15];
    }

//skapat 2 cases, där den ena sorterar uppåt och den andra vänder på denna sorterade lista
    public int[] SorteraTemp()
    {
        bool case1 = true;
        int tempOrderChoice;
        int[]temperaturer = new int[TempDataMaj.Length];
        Console.WriteLine("Välj ifall du vill ha temperaturerna i:");
        Console.WriteLine("\t1: stigande ordning");
        Console.WriteLine("\t2: fallande ordning");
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


            for (int i = 0; i < TempDataMaj.Length; i++)
            {
                temperaturer[i] = TempDataMaj[i].Temp;
                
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
//skriver ut alla dagar + temperaturer som överstiger det valda tröskelvärdet
    public void ValjOverstigandeDagar()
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
                    for (int i = 0; i < TempDataMaj.Length; i++)
                    {
                        if (chosenValue < TempDataMaj[i].Temp)
                        {
                            Console.WriteLine($"{TempDataMaj[i].Date}: {TempDataMaj[i].Temp}°C");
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
    
    //skapat upp olika scenarion beroende på användarens input.
    public void BeforeandAfter(){
       int chosenValue;
       bool cases = true;
       bool lastTry = false;
       Console.WriteLine("välj ett datum i Maj för att få den dagens temperatur samt dagen innan och efter:");
       bool choice = int.TryParse(Console.ReadLine(), out chosenValue);

       while (cases)
       {
           //Scenario 1
           if (!choice)
           {
               Console.WriteLine("Felaktigt värde, försök igen fast med siffror!");
               choice = int.TryParse(Console.ReadLine(), out chosenValue); 
           }
            //Scenario 2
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
                       Console.WriteLine($"Önskad dag: {TempDataMaj[index].Date}, temp:{TempDataMaj[index].Temp}°C");
                       Console.WriteLine($"Dagen efter:{TempDataMaj[index+1].Date}, temp:{TempDataMaj[index+1].Temp}°C");
                       break;
                   }
                   else if (index == 30)
                   {
                       Console.WriteLine($"Dagen innan: {TempDataMaj[index-1].Date}, temp:{TempDataMaj[index-1].Temp}°C");
                       Console.WriteLine($"Önskad dag: {TempDataMaj[index].Date}, temp:{TempDataMaj[index].Temp}°C");
                       Console.WriteLine("Dagen efter går ej att nås, ty detta är i juni");
                       break;
                   }
                   else
                   {
                       Console.WriteLine($"Dagen innan: {TempDataMaj[index-1].Date}, temp:{TempDataMaj[index-1].Temp}°C");
                       Console.WriteLine($"Önskad dag: {TempDataMaj[index].Date}, temp:{TempDataMaj[index].Temp}°C");
                       Console.WriteLine($"Dagen efter:{TempDataMaj[index+1].Date}, temp:{TempDataMaj[index+1].Temp}°C");
                       break;
                   
                       
                   }
               }
               
            
           }
           
       }
       
    }
//Vi loopar igenom en array inuti en array, och jämför ifall det finns flera dagar med samma temperatur.
//Högst antal dagar med samma temperatur är vad som sparas.
    public void VanligasteTemp()
    {

        int hogstaVarde = 0;
        int vanligastTemp = 0;

        foreach (Temperaturdata t in TempDataMaj)
        {
            int vanligast = 0;
            foreach (Temperaturdata compareT in TempDataMaj)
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
            Console.WriteLine($"Vanligaste temperaturen var {vanligastTemp}°C. Den uppmättes totalt: {hogstaVarde} dagar.");
            
    } 
    
}