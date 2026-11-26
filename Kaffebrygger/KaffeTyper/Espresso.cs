partial class Program
{
    static void Espresso()
    {
        Console.WriteLine("Espresso valgt (espressobønner)");
        if (SpoergJaNej("Ønskes styrke ændret?"))
            Console.WriteLine($"Valgt styrke: {Styrke()} g bønner");
    }
}