using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

class Program
{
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
        tok = Console.In.ReadToEnd().Split(new[] { ' ', '\t', '\r', '\n' },
                                           StringSplitOptions.RemoveEmptyEntries);
        var sb = new StringBuilder();

        int n = NextInt();
        long sum = 0;
        for (int i = 0; i < n; i++) sum += NextLong();
        sb.Append(sum).Append('\n');

        Console.Write(sb.ToString());   // egyszerre írunk ki: gyors
    }
}

