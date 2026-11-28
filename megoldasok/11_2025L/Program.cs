// =====================================================================
// 2025 L – Tócsa
// ---------------------------------------------------------------------
// A FELADAT
//   Hőmérsékletek sora. A leghosszabb egybefüggő szakasz hossza kell,
//   amiben legfeljebb EGY nem pozitív (≤ 0) érték van.
//   (A szabályt a feladat oldalán lévő minta magyarázatából olvastuk ki.)
//
// ÖTLET – KÉT MUTATÓ, ugyanúgy, mint a 2024 E második részében
//   A szakaszt a bal és jobb mutató jelöli. Számoljuk, hány "hibás"
//   (≤ 0) érték van benne. A jobb mutató mindig lép. Ha a hibásak száma
//   1 fölé megy, a bal mutatót addig léptetjük, amíg egy hibás ki nem esik.
//   Minden lépés után megnézzük, hogy rekord-e az aktuális hossz.
//
//   Minta: 0 3 -2 -5 1 4 7 2 3 -2 5 8 0 1 9 13 10
//          a legjobb: 1 4 7 2 3 -2 5 8 → 8 hosszú, egy hibás (-2) van benne.
//
// HATÉKONYSÁG
//   O(n): minden elem egyszer jön be és legfeljebb egyszer esik ki.
//   A "minden szakaszt kipróbálunk" megoldás O(n²) vagy O(n³) lenne.
//
// BUKTATÓK
//   - Nincs darabszám a bemenetben: az összes beolvasott szám az adat.
//   - A 0 is hibás (≤ 0), nem csak a negatív.
// =====================================================================
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string[] szavak = Console.In.ReadToEnd().Split(new[] { ' ', '\t', '\r', '\n' },
                                                      StringSplitOptions.RemoveEmptyEntries);
        int n = szavak.Length;
        int[] t = new int[n];
        for (int i = 0; i < n; i++) t[i] = int.Parse(szavak[i]);

        int bal = 0;
        int hibas = 0;          // ennyi ≤ 0 érték van a [bal..jobb] szakaszban
        int leghosszabb = 0;

        for (int jobb = 0; jobb < n; jobb++)
        {
            if (t[jobb] <= 0) hibas++;

            while (hibas > 1)               // túl sok hibás: a bal szél lép
            {
                if (t[bal] <= 0) hibas--;
                bal++;
            }

            int hossz = jobb - bal + 1;
            if (hossz > leghosszabb) leghosszabb = hossz;
        }

        Console.WriteLine(leghosszabb);
    }
}
