using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_264
{
    public static bool CheckCharacterEqual(string one, string two, bool ignoreCase, int i, int j)
        {
            var characterEqual = ignoreCase
                ? char.ToUpperInvariant(one[i - 1]) == char.ToUpperInvariant(two[j - 1])
                : one[i - 1] == two[j - 1];
            return characterEqual;
        }
}