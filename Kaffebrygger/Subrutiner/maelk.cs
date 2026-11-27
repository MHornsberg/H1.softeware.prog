partial class Program
{
    static int Maelk()
    {
        Console.WriteLine("1. 15mL\n2. 20mL\n3. 25mL\n4. 30mL");
        Console.Write("Vælge Mængden af Mælk:");
        while (true)
        {
            string Valg = (Console.ReadLine() ?? "").Trim();
            _ = int.TryParse(Valg, out int parsedValg);

            if (parsedValg >= 1 && parsedValg <= 4)
            {
                switch (parsedValg)
                {
                    case 1:
                        return 15;
                    case 2:
                        return 20;
                    case 3:
                        return 25;
                    case 4:
                        return 30;
                }
            }
            Console.WriteLine("Ugyldigt Valg");
        }
    }
}

