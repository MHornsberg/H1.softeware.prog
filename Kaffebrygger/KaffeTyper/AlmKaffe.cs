partial class Program
{
    static void AlmKaffe()
    {
        Console.WriteLine("Alm. kaffe valgt (espressobønner)");
        if (SpoergJaNej("Ønsker du mælk?")) Console.WriteLine($"Vælge Mælk: {Maelk()} mL");
        if (SpoergJaNej("Ønsker du sukker?")) Console.WriteLine("Tilføj sukker");
        if (SpoergJaNej("Ønskes styrke ændret?")) Console.WriteLine($"Valgt styrke: {Styrke()} g bønner");
    }
}
