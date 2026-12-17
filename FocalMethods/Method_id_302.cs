using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_302
{
    public int BruteSearch(string T, string P)
            {
                int n = T.Length;
                int m = P.Length;
                for (int i = 0; i <= n - m; ++i)
                {
                    int j = 0;
                    while (j < m && P[j] == T[j+i])
                    {
                        ++j;
                    }
                    if (j == m)
                    {
                        return i;
                    }
                }
                return -1;
            }
}