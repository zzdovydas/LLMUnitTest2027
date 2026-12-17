using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_386
{
    public static long findFactorialIteratively(int number)
        { 
            long result = 1;
            for (int i = number; i > 0; i--)
            {
                result *= i;
            }
            return result;
        }
}