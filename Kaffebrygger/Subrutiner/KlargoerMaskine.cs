partial class Program
{
    static void KlargoerMaskine()
    {
        while (!SpoergJaNej("Er der vand nok?"))
        {
            Console.WriteLine("Fyld vand på. Tryk Enter efter påfyldning.");
            Console.ReadLine();
        }
        while (!SpoergJaNej("Er der kaffebønner?"))
        {
            Console.WriteLine("Fyld bønner på. Tryk Enter efter påfyldning.");
            Console.ReadLine();
        }
        Console.WriteLine("Start opvarmning");
        while (!SpoergJaNej("Er maskinen klar?"))
        {
            Console.WriteLine("Venter på varmt vand. Tryk Enter for at kontrollere igen.");
            Console.ReadLine();
        }
    }
}
