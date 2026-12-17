using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_415
{
    public static int[] PrefixFunction(string pattern)
            {
                int[] result = new int[pattern.Length];
                int prevResult = 0;
    
                for (int i = 1; i < result.Length; i++)
                {
                    result[i] = prevResult = pattern[prevResult] == pattern[i] ? prevResult + 1 : 0;
                }
                return result;
            }
}