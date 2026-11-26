using System.ComponentModel.Design;

int kaffevalg = vaelgekaffe();

Klargoerekaffe();
brygkaffe(Menu);
tilvalg();
Afslutbestilling();

int vaelgekaffe()
{   
    Console.WriteLine("Vælge kaffe:");
    Console.WriteLine("1. alm. Kaffe.");
    Console.WriteLine("2. Espresso");
    Console.WriteLine("3. Cáfe latte");
    Console.WriteLine("4. Machiato");

    while (true)
    {
        Console.Write("Indtast valg:");
        string svar = Console.ReadLine() ?? "";
    
        if (svar == "1")
        {
            return 1;
        }
        else if (svar == "2")
        {
            return 2;
        }
        else if (svar == "3")
        {
            return 3;
        }
        else if (svar == "4")
        {
            return 4;
        }
        else    
        {
            Console.WriteLine("Ugyldigt valg.");
        }
    }
}

void Klargoerekaffe()
{

    Console.Write("Er der vand nok? (ja/nej): ");
    string svar = Console.ReadLine() ?? "";
    bool vandNok = svar.ToLower() == "ja";

    while (!vandNok)
    {
        Console.WriteLine("Fyld vand på.");

        Console.Write("Er der nu vand nok? (ja/nej): ");
        svar = Console.ReadLine() ?? "";
        vandNok = svar.ToLower() == "ja";
    }

    Console.Write("Er der te nok? (ja/nej): ");
    svar = Console.ReadLine() ?? "";
    bool Nok = svar.ToLower() == "ja";

    while (!Nok)
    {
        Console.WriteLine("Fyld te på.");

        Console.Write("Er der nu te nok? (ja/nej): ");
        svar = Console.ReadLine() ?? "";
        Nok = svar.ToLower() == "ja";
    }

    Console.WriteLine("Start opvarmning.");

    Console.Write("Er maskinen klar? (ja/nej): ");
    svar = Console.ReadLine() ?? "";
    bool maskineKlar = svar.ToLower() == "ja";

    while (!maskineKlar)
    {
        Console.WriteLine("Venter på varmt vand.");

        Console.Write("Er maskinen klar? (ja/nej): ");
        svar = Console.ReadLine() ?? "";
        maskineKlar = svar.ToLower() == "ja";
    }
}

void Brygkaffe(int menu)
{
    int traekketidMinutter = 0;

    if (menu == 1)
    {
        Console.WriteLine("Mild te.");
        traekketidMinutter = 2;
    }
    else if (menu == 2)
    {
        Console.WriteLine("Mellem te.");
        traekketidMinutter = 3;
    }
    else if (menu == 3)
    {
        Console.WriteLine("Stærk te.");
        traekketidMinutter = 5;
    }
    else
    {
        Console.WriteLine("Ugyldigt tevalg.");
        Brygkaffe(vaelgekaffe());
        return;
    }

    Console.WriteLine("Tebrygningen starter.");

    Console.WriteLine(
        $"Trækketid: {traekketidMinutter} minutter");

    int millisekunderPrMinut = 60000;

    System.Threading.Thread.Sleep(
        traekketidMinutter * millisekunderPrMinut);

    Console.WriteLine("Tebrygningen er færdig.");
}

void HaandterTilvalg()
{

    Console.Write("Ønsker du mælk? (ja/nej): ");
    string svar = Console.ReadLine() ?? "";
    bool maelk = svar.ToLower() == "ja";

    if (maelk)
    {
        Console.WriteLine("Tilføj mælk.");
    }

    Console.Write("Ønsker du sukker? (ja/nej): ");
    svar = Console.ReadLine() ?? "";
    bool sukker = svar.ToLower() == "ja";

    if (sukker)
    {
        Console.WriteLine("Tilføj sukker.");
    }
}

void AfslutBestilling()
{
    Console.WriteLine("Din Kaffe er klar. -- Velbekomme --");
}