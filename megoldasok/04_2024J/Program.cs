// =====================================================================
// 2024 J – PIN
// ---------------------------------------------------------------------
// A FELADAT
//   Telefonbillentyűzet (1 2 3 / 4 5 6 / 7 8 9, a 0 a 8 alatt). Minden
//   megfigyelt jegy lehet önmaga vagy egy vízszintes/függőleges szomszédja.
//   Ki kell írni az összes lehetséges kódot növekvő sorrendben.
//
// ÖTLET
//   Minden gombhoz felírjuk a lehetséges jegyeket, aztán a kódokat
//   jegyenként építjük fel: az eddigi kezdetek mindegyikét kiegészítjük a
//   következő jegy minden lehetőségével. Így nem kell előre tudni a kód
//   hosszát (ugyanezt rekurzióval/backtrackinggel is meg lehet írni).
//
// HATÉKONYSÁG
//   Legfeljebb 5^8 = 390 625 kód, 0,2 másodperc alatt kész.
//
// BUKTATÓK
//   - A kód szöveg, nem szám: a "004" vezető nullái kellenek.
//   - Sok kód: egyetlen string.Join + Console.WriteLine, ne soronként írjunk.
// =====================================================================
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

class Program
{
    static void Main()
    {
        // 1. BEOLVASÁS
        // A megfigyelt kódot a standard inputról olvassuk (NEM fájlból!),
        // mert a bíráló is így adja oda. Futtatás: dotnet run < minta1.be
        // A Trim() levágja a sor végi szóközt / sortörést, ha van.
        string megfigyelt = Console.ReadLine().Trim();

        // 2. A BILLENTYŰZET LEÍRÁSA
        //      1 2 3
        //      4 5 6
        //      7 8 9
        //        0
        // A lehetseges[d] szöveg azokat a számjegyeket tartalmazza, amik a d gomb
        // helyett lenyomódhattak: maga a d, plusz a fölötte, alatta, balra és jobbra
        // lévő gomb (átlós nem). Pl. a 0-nak csak a 8 a szomszédja.
        // FONTOS: mindegyik növekvő sorrendben van felírva, ettől lesz a végén
        // a kódok listája magától növekvő sorrendű.
        string[] lehetseges = new string[10];
        lehetseges[0] = "08";
        lehetseges[1] = "124";
        lehetseges[2] = "1235";
        lehetseges[3] = "236";
        lehetseges[4] = "1457";
        lehetseges[5] = "24568";
        lehetseges[6] = "3569";
        lehetseges[7] = "478";
        lehetseges[8] = "05789";
        lehetseges[9] = "689";

        // 3. A KÓDOK FELÉPÍTÉSE JEGYENKÉNT
        // Ötlet: először az 1 jegyű kezdeteket írjuk fel, aztán mindegyiket
        // kiegészítjük a 2. jegy összes lehetőségével, és így tovább.
        // Példa a "007" bemenetre:
        //   kezdetben:      ""                       (1 üres kód)
        //   1. jegy (0):    "0", "8"                 (2 kód)
        //   2. jegy (0):    "00", "08", "80", "88"   (4 kód)
        //   3. jegy (7):    "004", "007", "008", "084", ...  (12 kód)
        // Így nem kell tudnunk előre, hány jegyű a kód: ugyanaz a ciklus
        // működik 1 és 8 jegyre is.
        // A kódokat szövegként (string) tároljuk, nem számként, mert a "004"
        // vezető nullái kellenek a kiíráshoz.
        List<string> kodok = new List<string>();
        kodok.Add("");

        for (int i = 0; i < megfigyelt.Length; i++)
        {
            // a megfigyelt kód i-edik jegye számként (a '7' karakterből 7 lesz)
            int jegy = megfigyelt[i] - '0';

            List<string> ujKodok = new List<string>();
            for (int k = 0; k < kodok.Count; k++)
            {
                // minden eddigi kezdethez hozzáfűzzük az összes lehetséges jegyet
                for (int j = 0; j < lehetseges[jegy].Length; j++)
                {
                    ujKodok.Add(kodok[k] + lehetseges[jegy][j]);
                }
            }
            kodok = ujKodok;   // innentől a hosszabb kódokkal dolgozunk
        }

        // 4. KIÍRÁS
        // A feladat: a kódok egy sorban, EGY szóközzel elválasztva, a végén sortörés.
        // A string.Join pont ezt csinálja, és nem tesz szóközt a sor végére
        // (az "Formátumhiba" lenne).
        // 8 jegynél akár 390 625 kód is lehet; a Join egyszerre rakja össze
        // a szöveget, ezért ez gyors (soronkénti Console.Write lassú lenne).
        Console.WriteLine(string.Join(" ", kodok));
    }
}
