using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_128
{
    public static bool Matrix_IsIdentity(double[,] matrix)
        {
            for (var i = 0; i < matrix.GetLength(0); i++)
            {
                for (var j = 0; j < matrix.GetLength(1); j++)
                {
                    var value = matrix[i, j];
    
                    if (i == j && value != 1) return false;
                    if (i != j && value != 0) return false;
                }
            }
    
            return true;
        }
}