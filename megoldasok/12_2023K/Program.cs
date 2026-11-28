// =====================================================================
// 2023 K – Kirándulás Manhattanben
// ---------------------------------------------------------------------
// A FELADAT
//   n×m-es rács egész számokkal (lehetnek negatívak). A bal felső
//   sarokból a jobb alsóba csak JOBBRA vagy LE lépve kell eljutni úgy,
//   hogy az érintett mezők összege a legnagyobb legyen. Az utat kell kiírni.
//
// MIÉRT NEM JÓ MINDENT KIPRÓBÁLNI?
//   200×200-as rácson az utak száma kb. 10^119. Ez soha nem futna le.
//
// ÖTLET – DINAMIKUS PROGRAMOZÁS (DP)
//   Egy mezőre csak FELÜLRŐL vagy BALRÓL érkezhetünk. Ha tudjuk a legjobb
//   összeget, amivel a felső és a bal szomszédba el lehet jutni, akkor ide is:
//       legjobb[s,o] = racs[s,o] + max(legjobb[s-1,o], legjobb[s,o-1])
//   A táblázatot sorról sorra, balról jobbra töltjük ki, így mire egy
//   mezőhöz érünk, a felső és a bal szomszéd már kész.
//   Ez a DP lényege: a nagy feladat válaszát a kisebbek válaszaiból
//   rakjuk össze, és mindegyiket csak egyszer számoljuk ki.
//
// AZ ÚT VISSZAFEJTÉSE
//   A célból visszafelé lépkedünk: mindig abba a szomszédba (fel vagy
//   balra), amelyiknek nagyobb a legjobb[] értéke, hiszen onnan jöttünk.
//   A végén megfordítjuk a listát.
//
// HATÉKONYSÁG
//   n·m lépés (200·200 = 40 000), azonnal kész.
//
// BUKTATÓK
//   - Az első sorban csak balról, az első oszlopban csak felülről lehet jönni.
//   - Az összeg lehet negatív: a kezdőérték ne 0 legyen, hanem long.MinValue.
// =====================================================================
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string[] szavak = Console.In.ReadToEnd().Split(new[] { ' ', '\t', '\r', '\n' },
                                                      StringSplitOptions.RemoveEmptyEntries);
        int n = int.Parse(szavak[0]);
        int m = int.Parse(szavak[1]);
        long[,] racs = new long[n, m];
        int k = 2;
        for (int s = 0; s < n; s++)
            for (int o = 0; o < m; o++)
                racs[s, o] = long.Parse(szavak[k++]);

        // legjobb[s,o] = a legnagyobb összeg, amivel (0,0)-ból (s,o)-ba juthatunk
        long[,] legjobb = new long[n, m];
        for (int s = 0; s < n; s++)
        {
            for (int o = 0; o < m; o++)
            {
                if (s == 0 && o == 0)
                {
                    legjobb[s, o] = racs[s, o];
                    continue;
                }
                long felulrol = (s > 0) ? legjobb[s - 1, o] : long.MinValue;
                long balrol   = (o > 0) ? legjobb[s, o - 1] : long.MinValue;
                legjobb[s, o] = Math.Max(felulrol, balrol) + racs[s, o];
            }
        }

        // visszafejtés a céltól a kezdőpontig
        List<string> ut = new List<string>();
        int ss = n - 1, oo = m - 1;
        while (true)
        {
            ut.Add(ss + "," + oo);
            if (ss == 0 && oo == 0) break;

            if (oo == 0) ss--;                         // csak felülről jöhettünk
            else if (ss == 0) oo--;                    // csak balról jöhettünk
            else if (legjobb[ss - 1, oo] >= legjobb[ss, oo - 1]) ss--;
            else oo--;
        }
        ut.Reverse();                                  // a kezdőponttól a célig

        Console.WriteLine(string.Join(" ", ut));
    }
}
