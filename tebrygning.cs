Console.Write("Er Stikket sat i? (ja/nej) : ");
string svar = Console.ReadLine() ?? "";
bool stikSatI = svar == "ja";
if (!stikSatI)
{
    Console.WriteLine("Sæt stikket I kontakten.");
}

Console.Write("Ønskes der sukker (ja/Nej) : ");
string svar1 = Console.ReadLine() ?? "";
bool sukker = svar1 == "ja";
if (!sukker)
{
    Console.WriteLine("forsæt.");
}

Console.Write("Ønskes der Mælk (ja/Nej) : ");
string svar2 = Console.ReadLine() ?? "";
bool maelk = svar2 == "ja";
if (!maelk)
{
    Console.WriteLine("forsæt.");
}

string bekraeftelse = "";
while (bekraeftelse != "Ja")
{
    Console.Write("Skriv ja for at forsætte: ");
    bekraeftelse = Console.ReadLine() ?? "";
}

Console.Write("Ønskes der sukker (Mild 2 min. | Mellem 3 min. | Stærk 5 min.) : ");
string svar1 = Console.ReadLine() ?? "";
bool sukker = svar1 == "ja";
if (!sukker)
{
    Console.WriteLine("Okay.");
}

int millisekunderPrMinut = 1000;
Console.WriteLine($"Trækketid: {traekketidMinutter} minutter");
System.Threading.Thread.Sleep(traeketidMinutter * millisekunderPrMinut);

VisStatus("Tebrygningen Starter.");

void VisStatus(string besked)
{
    Console.WriteLine(besked);
}
