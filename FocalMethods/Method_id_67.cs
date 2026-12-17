using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_67
{
    public static int tenExponent(int x)
            {
                int result = 1;
                for (int i = x; i > -1; i--)
                {
                    result *= 10;
                }
                return result;
            }
}