partial class Program
{
    static int VaelgKaffe()
    {
        Console.WriteLine("1. Alm. kaffe\n2. Espresso\n3. Café latte\n4. Macchiato");
        while (true)
        {
            string Valg = (Console.ReadLine() ?? "").Trim();
            _ = int.TryParse(Valg, out int parsedValg);

            if (parsedValg >= 1 && parsedValg <= 4)
                return parsedValg;

            else
            {
                Console.WriteLine("Ugyldigt Valg");
            }
        }
    }
}