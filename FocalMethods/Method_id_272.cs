using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_272
{
    public static int ShiftPatternAfterBadCharacter(string text, int shift, int index, int[] badCharacterTable, bool ignoreCase)
        {
            var character = ignoreCase ? char.ToUpperInvariant(text[shift + index]) : text[shift + index];
            return shift + Math.Max(1, index - badCharacterTable[character]);
        }
}