partial class Program
{
    static void AlmKaffe()
    {
        Console.WriteLine("Alm. kaffe valgt (espressobønner)");
        if (SpoergJaNej("Ønsker du mælk?")) 
        { 
            int maelkValg = Maelk(); 
            Console.WriteLine($"Mælk tilføjet: {maelkValg} mL");
        }
        if (SpoergJaNej("Ønsker du sukker?")) Console.WriteLine("Tilføj sukker");
        if (SpoergJaNej("Ønskes styrke ændret?")) Console.WriteLine($"Valgt styrke: {Styrke()} g bønner");
    }
}
