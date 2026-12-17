using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_509
{
    public BigInteger[,] BigMulMatrix(BigInteger[,] a, BigInteger[,] b, BigInteger d)
        {
            // matrix row x column
            // matrix length
            int ni = a.GetLength(0), nj = b.GetLength(1), nk = b.GetLength(0);
            var result = new BigInteger[ni, nj];
    
            // reverse matrix b
            var bt = new BigInteger[nj, nk];
            for (var i = 0; i < nk; i++)
            {
                for (var j = 0; j < nj; j++)
                {
                    bt[i, j] = b[j, i];
                }
            }
    
            BigInteger sum = 0;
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