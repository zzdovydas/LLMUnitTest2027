using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_508
{
    public long[,] MulMatrix(long[,] a, long[,] b, long d)
        {
            // matrix row x column
            // matrix length
            int ni = a.GetLength(0), nj = b.GetLength(1), nk = b.GetLength(0);
            // reverse matrix b
            var result = new long[ni, nj];
    
            // reverse matrix b
            var bt = new long[nj, nk];
            for (var i = 0; i < nk; i++)
            {
                for (var j = 0; j < nj; j++)
                {
                    bt[i, j] = b[j, i];
                }
            }
    
            var sum = 0L;
            // column # of matrix a
            for (var i = 0; i < ni; i++)
            {
                // column # of matrix b
                for (var j = 0; j < nj; j++)
                {
                    sum = 0;
                    // row # of matrix b
                    for (var k = 0; k < nk; k++)
                    {
                        sum += a[i, k] * bt[j, k];
                    }
                    result[i, j] = sum;
                }
            }
    
            return result;
        }
}