// =====================================================================
// 2023 B – Brainf.ck
// ---------------------------------------------------------------------
// A FELADAT
//   Egy pici programnyelv értelmezőjét kell megírni. 100 cellás szalag,
//   egy mutató. Parancsok:
//     >  mutató jobbra        <  mutató balra
//     +  cella + 1            -  cella - 1
//     .  a cella értékének kiírása
//     [  ha a cella 0, ugrás a párja (]) UTÁN
//     ]  ha a cella nem 0, ugrás vissza a párjához ([)
//     ,ddd  a cellába a háromjegyű ddd szám kerül
//
// ÖTLET
//   1) Futtatás ELŐTT megkeressük minden zárójel párját egy VEREMMEL
//      (Stack): '[' esetén betesszük a helyét, ']' esetén kivesszük a
//      legutóbbit, az a párja. Ez ugyanaz, mint a zárójelek párosítása
//      egy matekos kifejezésben.
//   2) Utána egy ciklus megy végig a programon (ip = hol tartunk), és egy
//      if-láncban végrehajtjuk az aktuális parancsot.
//
// HATÉKONYSÁG
//   A zárójelpárokat egyszer számoljuk ki, utána minden ugrás azonnali.
//   (Ha minden ugrásnál újra keresnénk a párt, az is átmenne, de lassabb.)
//
// BUKTATÓK
//   - Körkörös szalag: a 99. cella után a 0. jön, és fordítva.
//       jobbra: (p + 1) % 100       balra: (p + 99) % 100
//     (balra NEM (p - 1) % 100, mert C#-ban -1 % 100 = -1!)
//   - A cellák 0..255 között körbefordulnak: 255 + 1 = 0, 0 - 1 = 255.
//   - A ',' után 3 karaktert át kell ugrani, különben a számjegyeket
//     parancsnak néznénk.
//   - Kiírás: a számok szóközzel elválasztva, vezető nullák nélkül.
// =====================================================================
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        string program = Console.ReadLine().Trim();
        int hossz = program.Length;

        // 1) zárójelpárok: par[i] = az i. helyen álló zárójel párjának helye
        int[] par = new int[hossz];
        Stack<int> verem = new Stack<int>();
        for (int i = 0; i < hossz; i++)
        {
            if (program[i] == '[')
            {
                verem.Push(i);
            }
            else if (program[i] == ']')
            {
                int nyito = verem.Pop();     // a legutóbbi nyitott zárójel a párja
                par[i] = nyito;
                par[nyito] = i;
            }
        }

        // 2) futtatás
        int[] szalag = new int[100];
        int p = 0;                                   // a mutató
        List<string> kimenet = new List<string>();

        for (int ip = 0; ip < hossz; ip++)
        {
            char parancs = program[ip];

            if (parancs == '>') p = (p + 1) % 100;
            else if (parancs == '<') p = (p + 99) % 100;
            else if (parancs == '+') szalag[p] = (szalag[p] + 1) % 256;
            else if (parancs == '-') szalag[p] = (szalag[p] + 255) % 256;
            else if (parancs == '.') kimenet.Add(szalag[p].ToString());
            else if (parancs == ',')
            {
                // a következő 3 karakter egy szám, pl. ",007" → 7
                szalag[p] = int.Parse(program.Substring(ip + 1, 3)) % 256;
                ip += 3;                             // átugorjuk a számjegyeket
            }
            else if (parancs == '[' && szalag[p] == 0)
            {
                ip = par[ip];   // a ']'-re ugrunk; a for ciklus ip++-a utána lép
            }
            else if (parancs == ']' && szalag[p] != 0)
            {
                ip = par[ip];   // vissza a '['-re; az ip++ után a ciklus belsejében folytatjuk
            }
        }

        Console.WriteLine(string.Join(" ", kimenet));
    }
}
