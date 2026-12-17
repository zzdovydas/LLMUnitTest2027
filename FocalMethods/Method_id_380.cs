using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_380
{
    public static int Search(int[] input, int i, int j, int element)
        {
            while (true)
            {
                if (i == j)
                {
                    if (input[i] == element) return i;
    
                    return -1;
                }
    
                var mid = (i + j) / 2;
    
                if (input[mid] == element) return mid;
    
                if (input[mid] > element)
                {
                    j = mid;
                    continue;
                }
    
                i = mid + 1;
            }
        }
}