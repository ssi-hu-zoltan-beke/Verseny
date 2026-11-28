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
        long money = NextLong();
        int m = NextInt();
        var prices = new List<long>();
        while (HasNext()) prices.Add(NextLong());

        long answer = 0;
        // TODO

        Console.WriteLine(answer);
    }
}
