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
                return parsedValg;

            else
            {
                Console.WriteLine("Ugyldigt Valg");
            }
        }
    }
}
switch (Maelk) 
{
  case 1:
    Console.WriteLine("1. 15mL");
    break;
  case 2:
    Console.WriteLine("2. 20mL");
    break;
  case 3:
    Console.WriteLine("3. 25mL");
    break;
  case 4:
    Console.WriteLine("4. 30mL");
    break;
}