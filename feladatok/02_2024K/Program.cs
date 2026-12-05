using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

class Program
{
    public struct koordinata
    {
        public String nev;
        public int x;
        public int y;
        public int tavolsag;
        
        public bool van;
    }
    // Az egész bemenet szavakra (tokenekre) bontva; szóköz, tab, sortörés mind elválasztó.
    static string[] tok;
    static int pos = 0;
    static string Next() { return tok[pos++]; }
    static int NextInt() { return int.Parse(Next()); }
    static long NextLong() { return long.Parse(Next()); }
    // FONTOS: magyar gépen a tizedesjel vessző! InvariantCulture-rel a "2.5" is jól olvasódik.
    static double NextDouble() { return double.Parse(Next(), CultureInfo.InvariantCulture); }
    static bool HasNext() { return pos < tok.Length; }

    static void Main()
    {

        // A bemenetet a standard inputrol olvassuk (Console.ReadLine), nem fajlbol,
        // mert a biralo is igy adja oda. Futtatas: dotnet run < minta1.be
        string[] sorok = new string[8];

        List<koordinata> koordinatak = new List<koordinata>();
        koordinata seged = new koordinata();

        koordinata p = new koordinata();
        
        // sorok = be.Split('\n');
        
        int i = 0;

        // A terkep pontosan 8 sor, ezert 8 sort olvasunk be.
        // A Trim() levagja a sor vegi szokozt es a Windowsos sorveget (\r).
        while (i < 8)
        {
            sorok[i] = Console.ReadLine().Trim();
            string[] karakterek = sorok[i].Split(' ');
            for(int j = 0; j<8; j++)
            {   
                if (karakterek[j] == "p")
                {
                    p.nev = karakterek[j];
                    p.x = i;
                    p.y = j;
                }
                else if (karakterek[j] == "u" || karakterek[j] == "m")
                {
                    seged.nev = karakterek[j];
                    seged.x = i;
                    seged.y = j;
                    koordinatak.Add(seged);
                }
            }
            i++;
        }

        for (int j = 0; j < koordinatak.Count; j++)
        {
            koordinata aktualis = koordinatak[j];
            aktualis.tavolsag = Math.Abs(aktualis.x - p.x) + Math.Abs(aktualis.y - p.y);
            koordinatak[j] = aktualis;
            
        }
        koordinata legrovidebb = new koordinata();
        legrovidebb.tavolsag = Int32.MaxValue;


        bool van = false;
        for (int j = 0; j < koordinatak.Count; j++)
        {
                 if (koordinatak[j].nev == "u")
            {
                van = true;
            }
        }

        for (int j = 0; j < koordinatak.Count; j++)
        {
            koordinata aktualis = koordinatak[j];
            
       

            if (legrovidebb.tavolsag != 0 && aktualis.nev != "p" && legrovidebb.tavolsag > aktualis.tavolsag && van == true && aktualis.nev == "u"  )
            {
                legrovidebb.tavolsag = aktualis.tavolsag;
                legrovidebb.nev = aktualis.nev;
                legrovidebb.x = aktualis.x;
                legrovidebb.y = aktualis.y;

            }
            
            else if (legrovidebb.tavolsag != 0 && aktualis.nev != "p" && legrovidebb.tavolsag > aktualis.tavolsag && van == false)
            {
                legrovidebb.tavolsag = aktualis.tavolsag;
                legrovidebb.nev = aktualis.nev;
                legrovidebb.x = aktualis.x;
                legrovidebb.y = aktualis.y;
            }

       

        Console.WriteLine(van);
        }
        Console.WriteLine($"{legrovidebb.nev} ({legrovidebb.x}, {legrovidebb.y}) távolság: {legrovidebb.tavolsag}");
        

        


    }
}




