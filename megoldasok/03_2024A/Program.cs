// =====================================================================
// 2024 A – Bináris átalakítások
// ---------------------------------------------------------------------
// A FELADAT
//   Az n bináris alakja mögé írjuk a legrövidebb (azonos hosszon a
//   legkisebb) bitsorozatot, hogy a szám osztható legyen 5-tel.
//   A kapott számot kell kiírni tízes számrendszerben.
//
// ÖTLET – stringek helyett egy kis matek
//   Ha egy bináris szám mögé egy 0-t írunk, a szám a KÉTSZERESÉRE nő
//   (101 → 1010, vagyis 5 → 10). Ha 1-est, akkor kétszeres + 1.
//   Ha L darab bitet írunk mögé, és ezek együtt az s számot adják, akkor
//       eredmény = n · 2^L + s,   ahol 0 ≤ s < 2^L.
//   Próbáljuk sorban az L = 1, 2, 3, ... hosszakat. Adott L-nél azt a
//   legkisebb s-t keressük, amivel n · 2^L + s osztható 5-tel:
//       s = (5 - (n · 2^L) % 5) % 5        (ez 0..4 közötti)
//   Ha ez az s belefér L bitbe (s < 2^L), akkor megvan a válasz.
//   Példa: n = 8. L = 1: 16 % 5 = 1, s = 4, de 4 nem fér el 1 biten.
//          L = 2: 32 % 5 = 2, s = 3 < 4, jó → 32 + 3 = 35.
//
// HATÉKONYSÁG
//   L legfeljebb 3 lesz (3 biten már 0..7 bármelyik s elfér). Azonnal kész.
//
// BUKTATÓK
//   - n lehet nagy: long-ot használunk. (n << L) ugyanaz, mint n · 2^L.
//   - A külső % 5 kell: ha (n · 2^L) már osztható 5-tel, akkor s = 0 legyen, ne 5.
// =====================================================================
using System;

class Program
{
    static void Main()
    {
        long n = long.Parse(Console.ReadLine().Trim());

        for (int L = 1; ; L++)                 // végtelen ciklus, a return állítja meg
        {
            long eltolt = n << L;              // n mögé L darab 0 bit = n · 2^L
            long s = (5 - eltolt % 5) % 5;     // ennyit kell hozzáadni, hogy osztható legyen 5-tel
            long hely = 1L << L;               // 2^L: ennyi különböző érték fér el L biten

            if (s < hely)
            {
                Console.WriteLine(eltolt + s);
                return;
            }
        }
    }
}
