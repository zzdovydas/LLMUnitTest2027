using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_367
{
    /// <summary>
        ///     Calculates number of matched characters that are not in the right order.
        /// </summary>
        public static int CalculateTranspositions(string s1, string s2, bool[] s1MatchedIndeces, bool[] s2MatchedIndeces)
        {
            var transpositions = 0;
            var s2Index = 0;
            for (var s1Index = 0; s1Index < s1.Length; s1Index++)
            {
                if (s1MatchedIndeces[s1Index])
                {
                    while (!s2MatchedIndeces[s2Index])
                    {
                        s2Index++;
                    }
    
                    if (s1[s1Index] != s2[s2Index])
                    {
                        transpositions++;
                    }
    
                    s2Index++;
                }
            }
    
            transpositions /= 2;
            return transpositions;
        }
}