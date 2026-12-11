namespace GIK299_L2_Labbgrupp65;

class Program
{
    static void Main(string[] args)
    {
        Temperaturdata.SkrivUtAlla();
        
        
        double medelTemp = Temperaturdata.BeraknaMedelTemp();

        Console.WriteLine($"Medeltemperaturen är: {medelTemp:f1} °C");

    }
}