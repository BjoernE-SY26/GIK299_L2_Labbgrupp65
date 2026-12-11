namespace GIK299_L2_Labbgrupp65;

class Program
{
    static void Main(string[] args)
    {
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

    }
}