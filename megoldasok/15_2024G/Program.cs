// =====================================================================
// 2024 G – A zár
// ---------------------------------------------------------------------
// A FELADAT
//   Egy nulla nélküli számjegysor. Ha az első jegy d, választunk egy k-t
//   (1 ≤ k ≤ d), letöröljük az első k karaktert, és az ÚJ első jegyből
//   levonunk k-t. A sort teljesen el kell tüntetni úgy, hogy az utolsó
//   lépésben az első jegy pontosan a hátralévő hossz legyen.
//   Lehetséges-e? (1 vagy 0)
//
// ÉRTELMEZÉS A MINTÁBÓL
//   A szöveg szerint csak akkor vonunk le, ha az eredmény pozitív marad.
//   Két olvasat van: (a) ilyenkor a lépés tilos, (b) ilyenkor a jegy
//   változatlan marad. A 3. minta (3531211749446117 → 1) csak a (b)-vel
//   jön ki. Tanulság: ha a szöveg nem egyértelmű, a minta dönt, és
//   érdemes mindkét változatot kipróbálni.
//
// ÖTLET – REKURZIÓ + MEMOIZÁLÁS (emlékező rekurzió, a DP egyik formája)
//   Egy lépés után az állapotot két szám írja le teljesen:
//     i = hányadik karaktertől tart még a sor,
//     v = mennyi most az első jegy értéke (a levonás után).
//   Nyer(i, v) = igaz, ha ebből az állapotból végig lehet csinálni:
//     - ha v pontosan a hátralévő hossz: igaz (az utolsó lépés tökéletes),
//     - különben kipróbálunk minden k-t, és ha valamelyik után nyerünk, igaz.
//   Ugyanaz az (i, v) állapot sokféle úton előjöhet. Ha mindig újra
//   kiszámolnánk, a próbálgatás exponenciálisan lassú lenne. Ezért az
//   eredményt egy táblázatba (memo) írjuk, és másodszor már onnan olvassuk.
//
// HATÉKONYSÁG
//   Állapot: hossz × 10 (v csak 1..9 lehet), mindegyikből ≤ 9 lépés.
//   Akár 10 000 jegyre is azonnali.
//
// BUKTATÓK
//   - Nagyon hosszú bemenetnél a mély rekurzió túlcsordíthatja a vermet
//     (StackOverflow → Futási hiba). Itt a sor nem hosszú, de ezt érdemes
//     tudni; ilyenkor ciklussal, hátulról kell kitölteni a táblázatot.
// =====================================================================
using System;

class Program
{
    static string sor;
    static int hossz;
    // memo[i, v]: 0 = még nem számoltuk ki, 1 = nyerhető, 2 = nem nyerhető
    static int[,] memo;

    static bool Nyer(int i, int v)
    {
        int hatra = hossz - i;                 // ennyi karakter van még hátra
        if (v == hatra) return true;           // pontosan az egészet töröljük: kész

        if (memo[i, v] != 0) return memo[i, v] == 1;   // már kiszámoltuk

        bool lehet = false;
        // k ≤ v (ennyit szabad törölni), és k < hatra (nem az utolsó lépés,
        // mert az utolsó lépést a fenti "v == hatra" eset kezeli)
        for (int k = 1; k <= v && k < hatra; k++)
        {
            int ujJegy = sor[i + k] - '0';            // az új első jegy
            int ujV = (ujJegy - k > 0) ? ujJegy - k : ujJegy;   // csak ha pozitív marad
            if (Nyer(i + k, ujV))
            {
                lehet = true;
                break;
            }
        }

        memo[i, v] = lehet ? 1 : 2;           // megjegyezzük
        return lehet;
    }

    static void Main()
    {
        sor = Console.ReadLine().Trim();
        hossz = sor.Length;
        memo = new int[hossz + 1, 10];

        bool valasz = Nyer(0, sor[0] - '0');
        Console.WriteLine(valasz ? 1 : 0);
    }
}
