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
        long[,] m = new long[n, n];
        for (int r = 0; r < n; r++)
            for (int c = 0; c < n; c++)
                m[r, c] = NextLong();

        bool ok = true;
        // TODO: csigavonal a középről a [0,0]-ig

        Console.WriteLine(ok ? 1 : 0);
    }
}
