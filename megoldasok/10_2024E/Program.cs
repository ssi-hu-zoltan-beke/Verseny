// =====================================================================
// 2024 E – A nagy emberrablás
// ---------------------------------------------------------------------
// A FELADAT
//   Van n pénzünk, m napra kell szoba, adottak a napi árak sorban.
//   1) Ha van m EGYMÁS UTÁNI nap, aminek az ára összesen ≤ n, akkor a
//      legolcsóbb ilyen összeg a válasz.
//   2) Ha nincs, akkor a leghosszabb olyan egymás utáni szakasz HOSSZA,
//      aminek az összege ≤ n.
//
// ÖTLET 1 – CSÚSZÓ ABLAK
//   Az m hosszú blokkokat nem adjuk össze mindig újra. Ha az ablakot
//   egyet jobbra toljuk, egy elem bejön, egy kiesik:
//       új összeg = régi összeg + a[i] - a[i - m]
//
// ÖTLET 2 – KÉT MUTATÓ
//   bal és jobb mutató jelöli a szakaszt. A jobb mindig egyet lép, és
//   hozzáadjuk az elemét. Ha az összeg túl nagy, a bal mutatót addig
//   léptetjük (és vonjuk ki az elemeit), amíg újra belefér.
//   Ez azért működik, mert az árak POZITÍVAK: egy elem elhagyása mindig
//   csökkenti az összeget.
//
// HATÉKONYSÁG
//   Mindkét rész O(n): minden elem legfeljebb egyszer jön be és egyszer
//   esik ki. (Itt csak 100 ár van, a dupla ciklus is átmenne, de a két
//   mutatós technika a nagy bemeneteknél kell, ezért itt érdemes megtanulni.)
//
// BUKTATÓK
//   - Az árak száma nincs megadva: ami a 2. sorban van, az mind ár.
//   - Ha m nagyobb, mint ahány nap van, az 1. rész nem lehetséges.
// =====================================================================
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string[] szavak = Console.In.ReadToEnd().Split(new[] { ' ', '\t', '\r', '\n' },
                                                      StringSplitOptions.RemoveEmptyEntries);
        long penz = long.Parse(szavak[0]);
        int m = int.Parse(szavak[1]);

        List<long> ar = new List<long>();
        for (int i = 2; i < szavak.Length; i++) ar.Add(long.Parse(szavak[i]));
        int napok = ar.Count;

        // ---- 1. rész: csúszó ablak, m hosszú blokkok ----
        long legolcsobb = long.MaxValue;     // még nem találtunk jót
        long ablak = 0;
        for (int i = 0; i < napok; i++)
        {
            ablak += ar[i];                  // bejön az i. nap
            if (i >= m) ablak -= ar[i - m];  // kiesik a túl régi nap
            // az ablak akkor teljes, ha már legalább m napot láttunk
            if (i >= m - 1 && ablak <= penz && ablak < legolcsobb)
                legolcsobb = ablak;
        }

        if (legolcsobb != long.MaxValue)
        {
            Console.WriteLine(legolcsobb);
            return;
        }

        // ---- 2. rész: két mutató, a leghosszabb beleférő szakasz ----
        int leghosszabb = 0;
        int bal = 0;
        long osszeg = 0;
        for (int jobb = 0; jobb < napok; jobb++)
        {
            osszeg += ar[jobb];
            while (osszeg > penz)            // túl drága: a bal szélről elhagyunk
            {
                osszeg -= ar[bal];
                bal++;
            }
            int hossz = jobb - bal + 1;
            if (hossz > leghosszabb) leghosszabb = hossz;
        }
        Console.WriteLine(leghosszabb);
    }
}
