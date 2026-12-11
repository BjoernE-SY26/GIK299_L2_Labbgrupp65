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
        
         foreach (var t in Månadsdata.TempDataMaj)
         {
             summa += t.Temp;

         }

         return (double)summa / Månadsdata.TempDataMaj.Length;
         
         
         
     }
     
     public static int SkrivUtHogstaTemp()
     {
         int hogstaTemp = Månadsdata.TempDataMaj[0].Temp;

         foreach (var t in Månadsdata.TempDataMaj)
         {
             if (t.Temp > hogstaTemp)
             {
                 hogstaTemp = t.Temp;
             }
         }

         foreach (var t in Månadsdata.TempDataMaj)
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

         foreach (var t in Månadsdata.TempDataMaj)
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
             temperaturer [i] = Månadsdata.TempDataMaj[i].Temp;
             
         }
         Array.Sort(temperaturer);
         
         return temperaturer[15];
     }


     
     
     
     
     

}



