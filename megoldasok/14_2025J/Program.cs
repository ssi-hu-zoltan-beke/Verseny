// =====================================================================
// 2025 J – Hógolyó
// ---------------------------------------------------------------------
// A FELADAT
//   Két számot kiválasztunk, és a különbségük abszolút értékére cseréljük
//   őket. Ezt addig ismételjük, amíg egy szám marad. Mi a lehető
//   legkisebb végeredmény?   Minta: 1 2 3 4 → 0.
//
// ÖTLET – mit jelent valójában a feladat?
//   Próbáljuk ki kézzel: |4 - 3| = 1, |2 - 1| = 1, |1 - 1| = 0.
//   Kifejtve: (4 - 3) - (2 - 1) = 4 - 3 - 2 + 1 = (4 + 1) - (3 + 2).
//   Minden szám vagy + vagy - előjellel kerül a végeredménybe. Vagyis a
//   számokat KÉT CSOPORTRA osztjuk, és a végeredmény a két csoport
//   összegének különbsége. (Ez fordítva is igaz: bármely kettéosztás
//   elérhető a lépésekkel; ez egy ismert feladat, "Last Stone Weight II".)
//   Tehát: osszuk két csoportra a számokat úgy, hogy a két összeg a
//   lehető legközelebb legyen egymáshoz.
//
// HOGYAN? – RÉSZHALMAZ-ÖSSZEG DP (subset sum)
//   lehet[s] = igaz, ha néhány számból pontosan s összeg kirakható.
//   Kezdetben csak lehet[0] igaz (semmit sem választunk).
//   Minden x számra: ha lehet[s - x] igaz volt, akkor lehet[s] is igaz.
//   Az s ciklus VISSZAFELÉ megy, ugyanazért, mint a hátizsáknál (2023 H):
//   így minden számot csak egyszer használunk.
//   Ha az egyik csoport összege s, a másiké (összes - s), a különbség
//   |összes - 2s|. Ennek a minimumát keressük.
//
// HATÉKONYSÁG
//   N · (összes) lépés. A pontos korlátok nem látszanak a feladat
//   oldalán; ha az összeg néhány százezer alatt van, ez bőven gyors.
//
// BUKTATÓK
//   - A "mindig a két legnagyobbat vonjuk ki" mohó (greedy) ötlet a mintán
//     még jó, de nem mindig: 3 3 2 2 2 esetén 2-t ad, a helyes válasz 0
//     (3 + 3 = 2 + 2 + 2). Mohó ötletnél mindig keressünk ellenpéldát!
// =====================================================================
using System;

class Program
{
    static void Main()
    {
        string[] szavak = Console.In.ReadToEnd().Split(new[] { ' ', '\t', '\r', '\n' },
                                                      StringSplitOptions.RemoveEmptyEntries);
        int n = int.Parse(szavak[0]);
        int[] a = new int[n];
        int osszes = 0;
        for (int i = 0; i < n; i++)
        {
            a[i] = int.Parse(szavak[i + 1]);
            osszes += a[i];
        }

        bool[] lehet = new bool[osszes + 1];
        lehet[0] = true;

        foreach (int x in a)
        {
            for (int s = osszes; s >= x; s--)      // visszafelé!
            {
                if (lehet[s - x]) lehet[s] = true;
            }
        }

        int legjobb = osszes;
        for (int s = 0; s <= osszes; s++)
        {
            if (lehet[s])
            {
                int kulonbseg = Math.Abs(osszes - 2 * s);
                if (kulonbseg < legjobb) legjobb = kulonbseg;
            }
        }

        Console.WriteLine(legjobb);
    }
}
