//Jeg har anvendt en partiel klasse, også kaldet en Partial Class, som gør det muligt at opdele én klasse i 
// flere C#-filer. På den måde har hver subrutine sin egen fil, men tilhører stadig den samme klasse. 
// Når programmet kompileres, samler compileren alle delene til én samlet klasse. Det gør koden mere 
// overskuelig og nemmere at vedligeholde.

partial class Program
{
    static void Main()
    {
        int kaffeValg = VaelgKaffe();

        KlargoerMaskine();

        BrygKaffe(kaffeValg);

        Tilvalg();

        AfslutBestilling();
    }
}
