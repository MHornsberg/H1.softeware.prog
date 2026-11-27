partial class Program
{
    static bool SpoergJaNej(string spoergsmaal)
    {
        while (true)
        {
            Console.Write(spoergsmaal + " (ja/nej): ");

            string svar = (Console.ReadLine() ?? "")
                .Trim().ToLowerInvariant();

            if (svar == "ja") return true;
            if (svar == "nej") return false;

            Console.WriteLine("Svar ja eller nej.");
        }
    }
}
