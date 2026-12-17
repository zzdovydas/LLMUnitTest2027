using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_406
{
    public static void PrintMatrix(int[,] matrix, string a, string b, StringBuilder sb)
            {
                sb.Append(String.Format("{0, 4}{0, 4}", "-", "-"));
                for (int x = 0; x < a.Length; x++)
                {
                    sb.Append(String.Format("{0, 4}", a[x]));
                }
                sb.Append("");
    
                for (int y = 0; y <= b.Length; y++)
                {
                    sb.Append(String.Format("{0, 4}", y != 0 ? b[y - 1] : '-'));
                    for (int x = 0; x <= a.Length; x++)
                    {
                        sb.Append(String.Format("{0, 4}", matrix[y, x]));
                    }
                    sb.Append("");
                }
            }
}