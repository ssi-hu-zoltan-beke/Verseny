// =====================================================================
// 2023 D – Leghosszabb (szorgalmi, ez a legnehezebb)
// ---------------------------------------------------------------------
// A FELADAT
//   N ≤ 20 jegy, mindegyiken egy szám. A leghosszabb láncot keressük
//   különböző jegyekből, ahol az egymás mellettieknek van közös
//   prímtényezőjük. A lánc hosszát kell kiírni.
//
// 1. LÉPÉS – GRÁF
//   Két számnak akkor van közös prímtényezője, ha a legnagyobb közös
//   osztójuk (lnko) nagyobb 1-nél. Ezt az euklideszi algoritmus adja.
//   Ha két jegy "összeköthető", húzzunk köztük élt: így egy GRÁFOT kapunk,
//   és benne a leghosszabb utat keressük, ahol minden csúcs legfeljebb
//   egyszer szerepel.
//
// MIÉRT NEHÉZ? MIÉRT SEGÍT AZ N ≤ 20?
//   A leghosszabb út keresésére általános esetben nincs gyors módszer.
//   De ha N ≤ 20, az eddig felhasznált jegyek HALMAZA leírható egy
//   20 bites számmal (BITMASZK): az i. bit 1, ha az i. jegyet már használtuk.
//   Például 0b00101 = a 0. és a 2. jegy van a láncban.
//   Ilyen halmazból 2^20 ≈ 1 millió van, ez még kezelhető.
//
// 2. LÉPÉS – DP A BITMASZKOKON
//   elerheto[maszk, utolso] = igaz, ha van olyan lánc, ami pontosan a
//   maszk jegyeit használja, és az "utolso" jegyre végződik.
//   - Kezdetben minden egyelemű lánc elérhető.
//   - Egy elérhető állapotból továbbléphetünk bármely j jegyre, ami még
//     nincs a maszkban, és össze van kötve az utolsóval.
//   - A maszkokat növekvő sorrendben dolgozzuk fel. Ez jó sorrend, mert a
//     továbblépés mindig nagyobb maszkot ad (egy új bitet bekapcsolunk).
//   A válasz: a legtöbb 1-es bitet tartalmazó elérhető maszk.
//
// BITMŰVELETEK, amik itt kellenek
//   (1 << j)               csak a j. bit 1
//   (maszk >> j) & 1       a j. bit értéke (0 vagy 1)
//   maszk | (1 << j)       a j. bit bekapcsolása
//
// HATÉKONYSÁG
//   2^20 · 20 állapot × 20 lépés ≈ 400 millió egyszerű művelet a legrosszabb
//   esetben. Ez 1-2 másodperc C#-ban; a valóságban sok állapot nem
//   elérhető, és azokat átugorjuk.
// =====================================================================
using System;

class Program
{
    static int Lnko(int a, int b)
    {
        while (b != 0)
        {
            int m = a % b;
            a = b;
            b = m;
        }
        return a;
    }

    static void Main()
    {
        string[] szavak = Console.In.ReadToEnd().Split(new[] { ' ', '\t', '\r', '\n' },
                                                      StringSplitOptions.RemoveEmptyEntries);
        int n = int.Parse(szavak[0]);
        int[] szam = new int[n];
        for (int i = 0; i < n; i++) szam[i] = int.Parse(szavak[i + 1]);

        // osszekotheto[i, j] = van-e közös prímtényezőjük
        bool[,] osszekotheto = new bool[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                osszekotheto[i, j] = (i != j) && Lnko(szam[i], szam[j]) > 1;

        int maszkokSzama = 1 << n;                    // 2^n
        bool[,] elerheto = new bool[maszkokSzama, n];
        for (int i = 0; i < n; i++)
            elerheto[1 << i, i] = true;               // egyelemű láncok

        int legjobb = 1;
        for (int maszk = 1; maszk < maszkokSzama; maszk++)
        {
            for (int utolso = 0; utolso < n; utolso++)
            {
                if (!elerheto[maszk, utolso]) continue;

                // hány jegy van ebben a láncban? (az 1-es bitek száma)
                int darab = 0;
                for (int b = 0; b < n; b++)
                    if (((maszk >> b) & 1) == 1) darab++;
                if (darab > legjobb) legjobb = darab;

                // továbblépés egy még nem használt, összeköthető jegyre
                for (int j = 0; j < n; j++)
                {
                    bool marBenneVan = ((maszk >> j) & 1) == 1;
                    if (!marBenneVan && osszekotheto[utolso, j])
                        elerheto[maszk | (1 << j), j] = true;
                }
            }
        }

        Console.WriteLine(legjobb);
    }
}
