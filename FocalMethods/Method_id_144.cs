using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_144
{
    public static void OutputMatrix(in int[,] matrix)
            {
                int n = matrix.GetLength(0);
                int m = matrix.GetLength(1);
                int i, j;
    
                for (i = 0; i < n; i++)
                {
                    for (j = 0; j < m; j++)
                    {
                        Console.Write(" {0}", matrix[i, j]);
                    }
                    Console.WriteLine();
                }
                Console.WriteLine();
            }
}