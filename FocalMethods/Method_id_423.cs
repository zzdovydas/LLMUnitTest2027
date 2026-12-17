using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_423
{
    internal static char Flip(char c)
            {
                switch (char.ToUpper(c))
                {
                    case 'A':
                        return 'T';
                    case 'T':
                        return 'A';
                    case 'G':
                        return 'C';
                    case 'C':
                        return 'G';
                    default:
                        throw new ArgumentOutOfRangeException(nameof(c));
                }
            }
}