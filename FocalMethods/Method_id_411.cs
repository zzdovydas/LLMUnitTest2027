using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_411
{
    public static int[] GetSubstringIndices(string s, string sub)
            {
                int[] result = new int[sub.Length];
                int pos = 0;
                for (int i = 0; i < s.Length && pos < sub.Length; i++)
                {
                    if (s[i] == sub[pos])
                    {
                        result[pos++] = i;
                    }
                }
                return result;
            }
}