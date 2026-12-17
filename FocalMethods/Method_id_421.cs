using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_421
{
    internal static bool[] CharToBits(char c)
            {
                c = char.ToUpper(c);
                return new[]
                {
                    (c == 'G') || (c == 'C'),
                    (c == 'T') || (c == 'C')
                };
            }
}