// =====================================================================
// 2023 I – Game of Life
// ---------------------------------------------------------------------
// A FELADAT
//   Conway életjátéka n×n-es táblán, I generáción át (x = élő, o = üres).
//   Élő cella 2 vagy 3 élő szomszéddal életben marad, különben meghal.
//   Üres cella pontosan 3 élő szomszéddal életre kel. 8 szomszéd van
//   (az átlósak is számítanak).
//
// ÖTLET
//   Tiszta szimuláció: pontosan azt csináljuk, amit a szöveg leír.
//   A LEGFONTOSABB: minden generációt egy ÚJ táblába számolunk, és csak a
//   régiből olvasunk. Ha helyben írnánk át, a sor későbbi cellái már a
//   megváltozott szomszédokat látnák, és rossz lenne az eredmény.
//
// HATÉKONYSÁG
//   n ≤ 100, I ≤ 100: 100 · 100 · 100 · 8 ≈ 8 millió lépés, bőven gyors.
//
// BUKTATÓK
//   - A táblán kívüli mezőket halottnak vesszük: a szélen ellenőrizni kell,
//     hogy ne indexeljünk ki a tömbből (az "Futási hiba" lenne).
//   - I = 0 is lehet: akkor a bemenetet kell változatlanul kiírni.
// =====================================================================
using System;
using System.Text;

class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine().Trim());
        int generaciok = int.Parse(Console.ReadLine().Trim());

        bool[,] tabla = new bool[n, n];          // true = élő
        for (int sor = 0; sor < n; sor++)
        {
            string line = Console.ReadLine().Trim();
            for (int oszlop = 0; oszlop < n; oszlop++)
                tabla[sor, oszlop] = line[oszlop] == 'x';
        }

        for (int g = 0; g < generaciok; g++)
        {
            bool[,] uj = new bool[n, n];         // ide számoljuk a következő állapotot

            for (int sor = 0; sor < n; sor++)
            {
                for (int oszlop = 0; oszlop < n; oszlop++)
                {
                    // élő szomszédok megszámolása: a 3×3-as négyzet, a közepe nélkül
                    int szomszed = 0;
                    for (int ds = -1; ds <= 1; ds++)
                    {
                        for (int dO = -1; dO <= 1; dO++)
                        {
                            if (ds == 0 && dO == 0) continue;          // saját magát nem
                            int ss = sor + ds, oo = oszlop + dO;
                            if (ss < 0 || ss >= n || oo < 0 || oo >= n) continue; // táblán kívül
                            if (tabla[ss, oo]) szomszed++;
                        }
                    }

                    if (tabla[sor, oszlop])
                        uj[sor, oszlop] = (szomszed == 2 || szomszed == 3);   // túlél?
                    else
                        uj[sor, oszlop] = (szomszed == 3);                    // megszületik?
                }
            }
            tabla = uj;                          // a generáció vége: csere
        }

        // kiírás: sok sor van, ezért StringBuilder-be gyűjtjük, és egyszerre írjuk ki
        StringBuilder ki = new StringBuilder();
        for (int sor = 0; sor < n; sor++)
        {
            for (int oszlop = 0; oszlop < n; oszlop++)
                ki.Append(tabla[sor, oszlop] ? 'x' : 'o');
            ki.Append('\n');
        }
        Console.Write(ki.ToString());
    }
}
