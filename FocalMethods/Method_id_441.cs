using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_441
{
    public static int GCDRecursive(int a, int b, int index, int denominator)
            {
                int smallerNumber = a < b ? a : b;
                if (index < smallerNumber)
                {
                    if (a % (index + 1) == 0 && b % (index + 1) == 0)
                    {
                        denominator = ++index;
                    }
                    index++;
                    return GCDRecursive(a, b, index, denominator);
                }
                else
                {
                    return denominator;
                }
            }
}