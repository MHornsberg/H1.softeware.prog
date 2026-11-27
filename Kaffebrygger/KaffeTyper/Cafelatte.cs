partial class Program
{
    static void CafeLatte()
    {
        // Flowdiagrammets side er tom. Kun valg simuleres.
        Console.WriteLine("Café latte valgt");
                if (SpoergJaNej("Ønskes styrke ændret?"))
            Console.WriteLine($"Valgt styrke: {Styrke()} g bønner");
    }
}
