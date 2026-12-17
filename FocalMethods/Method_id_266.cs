using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_266
{
    static int[,] CreateLongestCommonSubsequenceMatrix(string one, string two, bool ignoreCase)
        {
            var lcsMatrix = new int[one.Length + 1, two.Length + 1];
                
            for (var i = 1; i <= one.Length; i++)
            {
                for (var j = 1; j <= two.Length; j++)
                {
                    var characterEqual = ignoreCase
                        ? char.ToUpperInvariant(one[i - 1]) == char.ToUpperInvariant(two[j - 1])
                        : one[i - 1] == two[j - 1];
                    if (characterEqual)
                    {
                        lcsMatrix[i, j] = lcsMatrix[i - 1, j - 1] + 1;
                    }
                    else
                    {
                        lcsMatrix[i, j] = Math.Max(lcsMatrix[i - 1, j], lcsMatrix[i, j - 1]);
                    }
                }
            }
                
            return lcsMatrix;
        }
}