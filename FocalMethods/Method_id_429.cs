using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_429
{
    public static int[,] Search(char[] a, char[] b)
            {
                if (a is null)
                    throw new ArgumentNullException(nameof(a));
                if (b is null)
                    throw new ArgumentNullException(nameof(b));
    
                var result = new int[a.Length, b.Length];
    
                for (int i = 1; i < a.Length; i++)
                {
                    for (int j = 1; j < b.Length; j++)
                    {
                        result[i, j] = a[i] == b[j]
                            ? result[i - 1, j - 1] + 1
                            : Math.Max(result[i, j - 1], result[i - 1, j]);
                    }
                }
    
                return result;
            }
}