using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

class Program
{
    // Az egész bemenet szavakra (tokenekre) bontva.
    static string[] tok;
    static int pos = 0;
    static string Next() { return tok[pos++]; }
    static int NextInt() { return int.Parse(Next()); }
    static long NextLong() { return long.Parse(Next()); }
    static double NextDouble() { return double.Parse(Next(), CultureInfo.InvariantCulture); }
    static bool HasNext() { return pos < tok.Length; }

    static void Main()
    {
        tok = Console.In.ReadToEnd().Split(new[] { ' ', '\t', '\r', '\n' },
                                           StringSplitOptions.RemoveEmptyEntries);
        int n = NextInt();
        int[] c = new int[n];
        for (int i = 0; i < n; i++) c[i] = NextInt();

        int best = 1;
        // TODO

        Console.WriteLine(best);
    }
}
