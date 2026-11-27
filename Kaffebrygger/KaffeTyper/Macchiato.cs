partial class Program
{
    static void Macchiato()
    {
        // Flowdiagrammets side er tom. Kun valg simuleres.
        Console.WriteLine("Macchiato valgt");
        if (SpoergJaNej("Ønskes styrke ændret?")) Console.WriteLine($"Valgt styrke: {Styrke()} g bønner");
    }
}