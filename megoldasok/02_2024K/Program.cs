// =====================================================================
// 2024 K – A térkép
// ---------------------------------------------------------------------
// A FELADAT
//   8×8-as térkép: p = ahol állunk, u = valószínű hely, m = kevésbé
//   valószínű hely. Ha van u, csak az u-k közül, különben az m-ek közül
//   kell kiírni a p-hez LEGKÖZELEBBIEKET (ha több is ugyanolyan közel van,
//   mindet), [sor,oszlop] alakban, sor, majd oszlop szerint rendezve.
//
// ÖTLET
//   Falak nincsenek, ezért a távolság egy képlet (Manhattan-távolság):
//       |sor1 - sor2| + |oszlop1 - oszlop2|
//   Nem kell útkeresés (BFS), elég minden célmezőre kiszámolni.
//   A legközelebbieket EGY menetben gyűjtjük: ha kisebb távolságot
//   találunk, a lista újraindul; ha ugyanakkorát, bővül.
//
// HATÉKONYSÁG
//   64 mező, bármi gyors. A sorfolytonos bejárás (előbb 0. sor balról
//   jobbra, aztán 1. sor ...) miatt a találatok eleve jó sorrendben vannak.
//
// BUKTATÓK
//   - A kimenet pontosan "[1,1] [2,0]" alakú legyen, semmi más szöveg.
//   - Holtverseny: mindet ki kell írni, nem csak az elsőt.
// =====================================================================
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // A mezők szóközzel elválasztva jönnek: szavakra bontva pont 64 szót kapunk.
        string[] szavak = Console.In.ReadToEnd().Split(new[] { ' ', '\t', '\r', '\n' },
                                                      StringSplitOptions.RemoveEmptyEntries);

        char[,] terkep = new char[8, 8];
        int pSor = 0, pOszlop = 0;
        bool vanU = false;

        for (int sor = 0; sor < 8; sor++)
        {
            for (int oszlop = 0; oszlop < 8; oszlop++)
            {
                terkep[sor, oszlop] = szavak[sor * 8 + oszlop][0];   // a szó első (egyetlen) karaktere
                if (terkep[sor, oszlop] == 'p') { pSor = sor; pOszlop = oszlop; }
                if (terkep[sor, oszlop] == 'u') vanU = true;
            }
        }

        // Melyik betűt keressük? Ha van u, akkor az u-t, különben az m-et.
        char cel = vanU ? 'u' : 'm';

        int legkisebb = int.MaxValue;              // az eddig talált legkisebb távolság
        List<string> eredmeny = new List<string>(); // az ilyen távolságú mezők

        for (int sor = 0; sor < 8; sor++)
        {
            for (int oszlop = 0; oszlop < 8; oszlop++)
            {
                if (terkep[sor, oszlop] != cel) continue;   // nem célmező, ugrás a következőre

                int tav = Math.Abs(sor - pSor) + Math.Abs(oszlop - pOszlop);

                if (tav < legkisebb)
                {
                    // új rekord: a régi lista már nem érdekes
                    legkisebb = tav;
                    eredmeny.Clear();
                }
                if (tav == legkisebb)
                {
                    eredmeny.Add("[" + sor + "," + oszlop + "]");
                }
            }
        }

        Console.WriteLine(string.Join(" ", eredmeny));
    }
}
