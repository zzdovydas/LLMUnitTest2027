using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_414
{
    public static double GetSymbolsPercentage(string s, char[] symbols)
            {
                int total = 0;
                foreach (var c in s)
                {
                    if (symbols.Contains(c))
                        total++;
                }
                return (double)total / s.Length;
            }
}