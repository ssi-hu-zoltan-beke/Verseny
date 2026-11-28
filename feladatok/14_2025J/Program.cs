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
        int[] a = new int[n];
        for (int i = 0; i < n; i++) a[i] = NextInt();

        int answer = 0;
        // TODO

        Console.WriteLine(answer);
    }
}
