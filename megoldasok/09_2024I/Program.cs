// =====================================================================
// 2024 I – Titkosítás
// ---------------------------------------------------------------------
// A FELADAT
//   Karakterkódok: a–z = 0..25, A–Z = 26..51, szóköz = 52 (összesen 53).
//   Titkosítás: y = K·x + L (mod 53). Két (eredeti, titkos) karakterpárból
//   ki kell találni K-t és L-t, és vissza kell fejteni a szöveget.
//
// ÖTLET – két egyenlet, két ismeretlen, csak "maradékos" számokkal
//   y1 = K·x1 + L   és   y2 = K·x2 + L      (mindkettő mod 53)
//   A kettőt kivonva L kiesik:  y1 - y2 = K·(x1 - x2)   (mod 53)
//   Ebből K = (y1 - y2) / (x1 - x2). Maradékos számoknál nem osztunk,
//   hanem az INVERZZEL szorzunk: a inverze az a szám, amivel a-t
//   szorozva 1 a maradék. Pl. mod 53-ban 2 inverze 27, mert 2·27 = 54 = 1 (mod 53).
//   Mivel 53 prím, a 0 kivételével mindennek van inverze, és 53 kicsi,
//   így egyszerűen végigpróbáljuk az 1..52 számokat.
//   Utána L = y1 - K·x1, és visszafejtés: x = (y - L) · inverz(K).
//
// HATÉKONYSÁG
//   Karakterenként néhány művelet. Azonnal kész.
//
// BUKTATÓK
//   - Negatív maradék: C#-ban (-3) % 53 = -3, nem 50! Ezért:
//       Mod(x) = ((x % 53) + 53) % 53
//   - Az első sort Console.ReadLine()-nal olvassuk, mert a szóköz is adat
//     (a szavakra bontó sablon itt rossz lenne!).
//   - A második sorban a karakterek a 0., 2., 4., 6. helyen vannak.
// =====================================================================
using System;
using System.Text;

class Program
{
    const int MOD = 53;

    // karakter → szám
    static int Kod(char c)
    {
        if (c >= 'a' && c <= 'z') return c - 'a';          // 'a' → 0
        if (c >= 'A' && c <= 'Z') return c - 'A' + 26;     // 'A' → 26
        return 52;                                          // szóköz
    }

    // szám → karakter
    static char Karakter(int x)
    {
        if (x < 26) return (char)('a' + x);
        if (x < 52) return (char)('A' + x - 26);
        return ' ';
    }

    // mindig 0..52 közötti maradék, negatív számra is
    static int Mod(int x)
    {
        return ((x % MOD) + MOD) % MOD;
    }

    // a inverze mod 53: az a szám, amivel a-t szorozva 1 a maradék
    static int Inverz(int a)
    {
        for (int x = 1; x < MOD; x++)
            if (a * x % MOD == 1) return x;
        return -1;   // ide nem jutunk, ha a nem 0
    }

    static void Main()
    {
        string szoveg = Console.ReadLine();
        string parok = Console.ReadLine();        // pl. "a x l Y"

        int x1 = Kod(parok[0]), y1 = Kod(parok[2]);
        int x2 = Kod(parok[4]), y2 = Kod(parok[6]);

        int K = Mod((y1 - y2) * Inverz(Mod(x1 - x2)));
        int L = Mod(y1 - K * x1);
        int Kinverz = Inverz(K);

        StringBuilder ki = new StringBuilder();
        foreach (char c in szoveg.TrimEnd('\r', '\n'))
        {
            int y = Kod(c);
            int x = Mod((y - L) * Kinverz);       // visszafejtés
            ki.Append(Karakter(x));
        }
        Console.WriteLine(ki.ToString());
    }
}
