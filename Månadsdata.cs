namespace GIK299_L2_Labbgrupp65;

public class Månadsdata
{
    //Till följd av dennes storlek så beslutade vi att det skulle vara lättast att överblicka ifall 
    //nedanstående "basdata" ligger skiljt från klassen med alla beräkningar (Temperaturdata.cs)
    
    // Vi har vidare valt att manuellt lägga in dagarnas temperaturer för att lättare kunna överblickade de resultat vi 
    //  får i tjärnuppgifterna, samt för att lätt kunna hålla koll på vår data vid testkörningar.
    public static Temperaturdata[] TempDataMaj { get; } =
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
        new Temperaturdata("lördag", "20/5", 14),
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
    
}