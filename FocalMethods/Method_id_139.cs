using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_139
{
    public static int Determinant(int[,] mat)
            {
                int[,] minor;
                int i, j, k, n;
                int res = 0;
    
                n = mat.GetLength(0);
                if (n != 1)
                {
                    for (k = 0; k < n; k++)
                    {
                        minor = new int[n - 1, n - 1];
                        for (i = 0; i < n - 1; i++)
                        {
                            for (j = 0; j < n - 1; j++)
                            {
                                minor[i, j] = j >= k ? mat[i + 1, j + 1] : mat[i + 1, j];
                            }
                        }
                        res += mat[0, k] * Determinant(minor) * (int)Math.Pow(-1, 2 + k);
                    }
                    return res;
                }
                else
                    return mat[0,0];//(mat[0,0] * mat[1,1] - mat[0,1] * mat[1,0]);
            }
}