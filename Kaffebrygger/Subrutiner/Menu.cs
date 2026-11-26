partial class Program
{
    static void Menu(int kaffeValg)
    {
        while (true)
        {
            if (kaffeValg == 1) { AlmKaffe(); return; }
            else if (kaffeValg == 2) { Espresso(); return; }
            else if (kaffeValg == 3) { CafeLatte(); return; }
            else if (kaffeValg == 4) { Macchiato(); return; }
            Console.WriteLine("Ugyldigt kaffevalg");
            kaffeValg = VaelgKaffe();
        }
    }
}
