partial class Program
{
    static int Styrke()
    {
        while (true)
        {
            Console.WriteLine("1. 15 g\n2. 20 g\n3. 25 g\n4. 30 g");
            Console.Write("Vælg styrke: ");
            if (int.TryParse(Console.ReadLine(), out int valg) && valg >= 1 && valg <= 4)
                return 10 + valg * 5;
            Console.WriteLine("Ugyldigt styrkevalg");
        }
    }
}