// =====================================================================
// 2023 H – Szavazás
// ---------------------------------------------------------------------
// A FELADAT
//   N körzet. Az i. körzetben A_i szavazó az A pártra, B_i a B pártra
//   szavaz, a körzet H_i mandátumot ér, egy szavazó átbeszélése G_i érme.
//   Mennyi a legkisebb költség, amivel A megszerzi a mandátumok többségét?
//
// 1. LÉPÉS – EGY KÖRZET KÖLTSÉGE
//   Egy körzetet az nyer, akinek több szavazója van. A + B páratlan, így a
//   győzelemhez (A + B + 1) / 2 szavazat kell. Ha A-nak ennyi nincs meg,
//   a hiányzó szavazókat át kell beszélni:
//       költség = G · max(0, (A + B + 1) / 2 - A)
//   (Ezt a képletet a feladat három mintája igazolja.)
//
// 2. LÉPÉS – MELYIK KÖRZETEKET VEGYÜK MEG? → HÁTIZSÁK-FELADAT
//   Minden körzet egy "tárgy": súlya a mandátumszám, ára a költség.
//   Legalább "többség" súlyt kell összeszedni, a lehető legolcsóbban.
//   Ez a klasszikus 0/1 HÁTIZSÁK (knapsack), a versenyek egyik
//   leggyakoribb DP-mintája.
//     dp[s] = a legkisebb költség, amivel PONTOSAN s mandátumot nyerünk
//     kezdetben dp[0] = 0, a többi "végtelen" (még nem elérhető)
//     minden körzetre: dp[s] = min(dp[s], dp[s - H] + költség)
//   A válasz: a legkisebb dp[s] az összes s ≥ többség közül.
//
//   MIÉRT VISSZAFELÉ megy az s ciklus? Mert így a dp[s - H] még a körzet
//   NÉLKÜLI állapotot mutatja, vagyis egy körzetet csak egyszer veszünk meg.
//   Előrefelé haladva ugyanazt a körzetet többször is "megvennénk".
//
// HATÉKONYSÁG
//   N · (összes mandátum) ≤ 100 · 1 000 000 = 10^8 egyszerű lépés.
//   C#-ban ez kb. fél-egy másodperc, belefér.
//
// BUKTATÓK
//   - A költségek összege nagy lehet: long kell.
//   - A "végtelen" ne long.MaxValue legyen, mert ahhoz hozzáadva
//     túlcsordul és negatív lesz. long.MaxValue / 4 biztonságos.
// =====================================================================
using System;

class Program
{
    static void Main()
    {
        string[] szavak = Console.In.ReadToEnd().Split(new[] { ' ', '\t', '\r', '\n' },
                                                      StringSplitOptions.RemoveEmptyEntries);
        int n = int.Parse(szavak[0]);

        int[] mandatum = new int[n];
        long[] koltseg = new long[n];
        int osszesMandatum = 0;

        for (int i = 0; i < n; i++)
        {
            long A = long.Parse(szavak[1 + 4 * i]);
            long B = long.Parse(szavak[2 + 4 * i]);
            mandatum[i] = int.Parse(szavak[3 + 4 * i]);
            long G = long.Parse(szavak[4 + 4 * i]);

            long kell = (A + B + 1) / 2;                  // ennyi szavazat kell a győzelemhez
            koltseg[i] = Math.Max(0, kell - A) * G;       // a hiányzók átbeszélése
            osszesMandatum += mandatum[i];
        }
        int tobbseg = osszesMandatum / 2 + 1;

        const long VEGTELEN = long.MaxValue / 4;
        long[] dp = new long[osszesMandatum + 1];
        for (int s = 1; s <= osszesMandatum; s++) dp[s] = VEGTELEN;
        dp[0] = 0;

        for (int i = 0; i < n; i++)
        {
            // visszafelé, hogy minden körzetet csak egyszer vegyünk
            for (int s = osszesMandatum; s >= mandatum[i]; s--)
            {
                long ujKoltseg = dp[s - mandatum[i]] + koltseg[i];
                if (ujKoltseg < dp[s]) dp[s] = ujKoltseg;
            }
        }

        long valasz = VEGTELEN;
        for (int s = tobbseg; s <= osszesMandatum; s++)
            if (dp[s] < valasz) valasz = dp[s];

        Console.WriteLine(valasz);
    }
}
