using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_362
{
    // Helper method to match for the "*" pattern.
        public static void MatchForZeroOrMore(string inputString, string pattern, bool[,] dp, int i, int j)
        {
            if (dp[i, j - 2])
            {
                dp[i, j] = true;
            }
            else if (inputString[i - 1] == pattern[j - 2] || pattern[j - 2] == '.')
            {
                dp[i, j] = dp[i - 1, j];
            }
            else
            {
                // Leave the default value of false
            }
        }
}