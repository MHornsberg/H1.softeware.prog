partial class Program
{
    static int VaelgKaffe()
    {
        Console.WriteLine("1. Alm. kaffe\n2. Espresso\n3. Café latte\n4. Macchiato");
        while (true)
        {
            Console.Write("Vælg kaffe: ");
            if (int.TryParse(Console.ReadLine(), out int valg) && valg >= 1 && valg <= 4)
                return valg;
            Console.WriteLine("Ugyldigt valg");
        }
    }
}