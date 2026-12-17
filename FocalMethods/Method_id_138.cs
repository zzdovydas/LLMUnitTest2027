using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_138
{
    static int[,] Transpose(in int[,] Trans)
            {
                int[,] mat;
                int n, m, i, j;
    
                n = Trans.GetLength(0);
                m = Trans.GetLength(1);
                mat = new int[m, n];
    
                for (i = 0; i < n; i++)
                {
                    for (j = 0; j < m; j++)
                    {
                        mat[j, i] = Trans[i, j];
                    }
                }
                return mat;
            }
}