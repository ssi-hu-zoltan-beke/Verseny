// =====================================================================
// 2024 H – A kód
// ---------------------------------------------------------------------
// A FELADAT
//   Írjuk ki n! (n faktoriális) prímtényezős felbontását, n ≤ 4000.
//   Pl. 25! = 2^22 * 3^10 * 5^6 * 7^3 * 11^2 * 13 * 17 * 19 * 23
//
// ÖTLET
//   4000! egy kb. 13 000 jegyű szám, ki sem tudjuk számolni. Nem is kell!
//   1) Mely prímek szerepelnek? n! = 1 · 2 · 3 · ... · n, tehát pontosan
//      az n-ig terjedő prímek. Ezeket ERATOSZTHENÉSZ SZITÁJA adja meg:
//      minden prím többszöröseit kihúzzuk, ami megmarad, az prím.
//   2) Mennyi a p prím kitevője? Számoljuk meg, hány tényezőben van benne p:
//        n/p   darab szám osztható p-vel,
//        n/p²  darab p²-tel (ezek még egy p-t adnak),
//        n/p³  darab p³-nal, ...
//      kitevő = n/p + n/p² + n/p³ + ...   (egész osztással)
//      Ez a LEGENDRE-képlet. Példa: 25!-ban a 2 kitevője
//        25/2 + 25/4 + 25/8 + 25/16 = 12 + 6 + 3 + 1 = 22.
//
// HATÉKONYSÁG
//   A szita n · log log n, gyakorlatilag n lépés. Azonnal kész.
//
// BUKTATÓK
//   - Kitevő 1: csak a prím (pl. "13"), különben "p^k".
//   - Elválasztó: " * " (szóköz, csillag, szóköz). string.Join ezt pontosan adja.
// =====================================================================
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine().Trim());

        // osszetett[i] == true, ha i nem prím (kihúztuk)
        bool[] osszetett = new bool[n + 1];
        List<string> tagok = new List<string>();

        for (int p = 2; p <= n; p++)
        {
            if (osszetett[p]) continue;            // nem prím, kihagyjuk

            // p prím: a többszöröseit kihúzzuk (p*p-től elég, a kisebbeket
            // már egy kisebb prím kihúzta)
            for (long t = (long)p * p; t <= n; t += p)
                osszetett[t] = true;

            // Legendre-képlet: n/p + n/p^2 + n/p^3 + ...
            int kitevo = 0;
            for (long hatvany = p; hatvany <= n; hatvany *= p)
                kitevo += (int)(n / hatvany);

            if (kitevo == 1) tagok.Add(p.ToString());
            else tagok.Add(p + "^" + kitevo);
        }

        Console.WriteLine(string.Join(" * ", tagok));
    }
}
