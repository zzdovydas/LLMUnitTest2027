using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_267
{
    static string GetLongestCommonSubsequenceBackTrack(int[,] lcsMatrix, string one, string two,
            int oneLength, int twoLength, bool ignoreCase)
        {
            if (oneLength == 0 || twoLength == 0)
            {
                return string.Empty;
            }
    
            var characterEqual = ignoreCase
                ? char.ToUpperInvariant(one[oneLength - 1]) == char.ToUpperInvariant(two[twoLength - 1])
                : one[oneLength - 1] == two[twoLength - 1];
            if (characterEqual)
            {
                return GetLongestCommonSubsequenceBackTrack(lcsMatrix, one, two, oneLength - 1, twoLength - 1,
                    ignoreCase) + one[oneLength - 1];
            }
    
            if (lcsMatrix[oneLength, twoLength - 1] > lcsMatrix[oneLength - 1, twoLength])
            {
                return GetLongestCommonSubsequenceBackTrack(lcsMatrix, one, two, oneLength, twoLength - 1, ignoreCase);
            }
    
            return GetLongestCommonSubsequenceBackTrack(lcsMatrix, one, two, oneLength - 1, twoLength, ignoreCase);
        }
}