using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_408
{
    public static void WalkBackwards(char[,] matrix, ref string resA, ref string resB)
            {
                string a = resA, b = resB;
                resA = "";
                resB = "";
                int pX = a.Length, pY = b.Length;
                while (pX != 0 && pY != 0)
                {
                    switch (matrix[pY, pX])
                    {
                        case 'd':
                            resA = a[pX - 1] + resA;
                            resB = "-" + resB;
                            pX--;
                            break;
                        case 'i':
                            resA = "-" + resA;
                            resB = b[pY - 1] + resB;
                            pY--;
                            break;
                        default:
                            resA = a[pX - 1] + resA;
                            resB = b[pY - 1] + resB;
                            pY--;
                            pX--;
                            break;
                    }
                }
            }
}