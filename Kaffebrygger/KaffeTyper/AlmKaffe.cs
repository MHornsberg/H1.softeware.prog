partial class Program
{
    static void AlmKaffe()
    {
        Console.WriteLine("Alm. kaffe valgt (espressobønner)");
        if (SpoergJaNej("Ønsker du mælk?")) Console.WriteLine("Tilføj mælk");
        if (SpoergJaNej("Ønsker du sukker?")) Console.WriteLine("Tilføj sukker");
    }
}
