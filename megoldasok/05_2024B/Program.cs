// =====================================================================
// 2024 B – Csigavonal
// ---------------------------------------------------------------------
// A FELADAT
//   Páratlan n×n-es mátrix. A középről jobbra indulunk, és az óramutatóval
//   ellentétesen (jobbra, fel, balra, le, ...) kifelé csavarodunk, amíg a
//   bal felső sarokba, a [0,0]-ba nem érünk. 1 a válasz, ha a bejárt
//   értékek sosem csökkennek, különben 0.
//
// ÖTLET
//   Rajzold le egy 5×5-ös rácson! A lépésszámok:
//       1 jobbra, 1 fel, 2 balra, 2 le, 3 jobbra, 3 fel, 4 balra ...
//   Vagyis két irányonként nő eggyel a lépésszám.
//   Az irányokat egy kis táblázatban tároljuk (IRÁNYTÖMB-trükk):
//       irány:        jobbra  fel  balra  le
//       sor változás:    0    -1     0     1
//       oszlop vált.:    1     0    -1     0
//   Fordulás = a következő irány: (irany + 1) % 4. Ezt sok rácsos
//   feladatnál lehet használni, érdemes megjegyezni.
//
// HATÉKONYSÁG
//   Legfeljebb n·n lépés, minden mezőt egyszer érintünk.
//
// BUKTATÓK
//   - A [0,0]-nál MEGÁLLUNK, nem járjuk be az egész mátrixot (a 2. minta
//     csak így ad 1-et). Ezt minden egyes lépés után ellenőrizni kell.
//   - "Nem csökken" = minden érték >= az előzőnél (az egyenlő is jó).
// =====================================================================
using System;

class Program
{
    static void Main()
    {
        string[] szavak = Console.In.ReadToEnd().Split(new[] { ' ', '\t', '\r', '\n' },
                                                      StringSplitOptions.RemoveEmptyEntries);
        int n = int.Parse(szavak[0]);
        long[,] m = new long[n, n];
        int k = 1;
        for (int sor = 0; sor < n; sor++)
            for (int oszlop = 0; oszlop < n; oszlop++)
                m[sor, oszlop] = long.Parse(szavak[k++]);

        //                 jobbra fel balra le
        int[] sorValt    = {   0,  -1,   0,   1 };
        int[] oszlopValt = {   1,   0,  -1,   0 };

        int s = n / 2, o = n / 2;      // a közép
        int irany = 0;                 // 0 = jobbra
        int hossz = 1;                 // ennyit lépünk egy irányba
        long elozo = m[s, o];
        bool jo = true;

        while (!(s == 0 && o == 0))
        {
            // ugyanazzal a hosszal két irányba megyünk, aztán nő a hossz
            for (int ketszer = 0; ketszer < 2; ketszer++)
            {
                for (int lepes = 0; lepes < hossz; lepes++)
                {
                    s += sorValt[irany];
                    o += oszlopValt[irany];

                    if (m[s, o] < elozo) jo = false;   // csökkent: rossz
                    elozo = m[s, o];

                    if (s == 0 && o == 0) break;        // célba értünk
                }
                if (s == 0 && o == 0) break;
                irany = (irany + 1) % 4;                // fordulás balra
            }
            hossz++;
        }

        Console.WriteLine(jo ? 1 : 0);
    }
}
