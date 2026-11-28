// =====================================================================
// 2025 A – Az elfoglalt Télapó
// ---------------------------------------------------------------------
// A FELADAT
//   N név jön. Az elsőt megtartjuk, utána egy nevet csak akkor, ha
//   ábécérendben az UTOLJÁRA MEGTARTOTT név után jön.
//
// ÖTLET
//   Elég egyszer végigmenni a neveken, és mindig csak azt kell fejben
//   tartani, ki volt az utolsó megtartott név. Ehhez hasonlítjuk az újat.
//
// HATÉKONYSÁG
//   Egy ciklus, N lépés. Ennél gyorsabb nem is lehet: minden nevet
//   legalább egyszer meg kell nézni.
//
// BUKTATÓK
//   - A mintában N = 5, de 6 név jön. Pontosan N nevet dolgozunk fel.
//   - Ábécérend: string.CompareOrdinal(a, b). A sima a.CompareTo(b) a gép
//     nyelvi beállítását használja (magyarul pl. a "cs" egy betű), ezért
//     más gépen más sorrendet adhat.
// =====================================================================
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Az egész bemenetet egyszerre beolvassuk, és szavakra bontjuk.
        // Így mindegy, hogy a nevek egy sorban vagy külön sorokban vannak.
        string[] szavak = Console.In.ReadToEnd().Split(new[] { ' ', '\t', '\r', '\n' },
                                                      StringSplitOptions.RemoveEmptyEntries);
        int n = int.Parse(szavak[0]);

        List<string> megtartott = new List<string>();

        for (int i = 1; i <= n; i++)          // a nevek a szavak[1] .. szavak[n] helyen vannak
        {
            string nev = szavak[i];

            if (megtartott.Count == 0)
            {
                // az első nevet mindig megtartjuk
                megtartott.Add(nev);
            }
            else
            {
                string utolso = megtartott[megtartott.Count - 1];
                // CompareOrdinal: negatív, ha nev < utolso; 0, ha egyenlők; pozitív, ha nev > utolso
                if (string.CompareOrdinal(nev, utolso) > 0)
                {
                    megtartott.Add(nev);
                }
            }
        }

        // egy sorban, egy szóközzel elválasztva (a sor végén nincs szóköz)
        Console.WriteLine(string.Join(" ", megtartott));
    }
}
