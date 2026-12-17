using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_263
{
    static int[,] CreateLevenshteinMatrix(string one, string two)
        {
            var matrix = new int[one.Length + 1, two.Length + 1];
    
            for (var i = 0; i <= one.Length; i++)
            {
                matrix[i, 0] = i;
            }
    
            for (var j = 0; j <= two.Length; j++)
            {
                matrix[0, j] = j;
            }
    
            return matrix;
        }
}