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
     public static double BeraknaMedelTemp(int [] TempDataMaj)
     {
         int summa = 0;
        
         foreach (var temp in TempDataMaj)
         {
             summa += temp;

         }

         return (double)summa / TempDataMaj.Length;
     }
}


