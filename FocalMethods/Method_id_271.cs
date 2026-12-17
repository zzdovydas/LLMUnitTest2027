using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_271
{
    public static int ShiftPatternToNextCharacterWithLastOccurrenceOfPattern(string text, int shift, int wordLength, int textLength, Span<int> badCharacterTable, bool ignoreCase)
        {
            return shift + (shift + wordLength < textLength ? wordLength - badCharacterTable[GetCharacter()] : 1);
    
            char GetCharacter()
            {
                return ignoreCase ? char.ToUpperInvariant(text[shift + wordLength]) : text[shift + wordLength];
            }
        }
}