using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_66
{
    public static int computeProduct(int x, int y)
            {
                int result;
                if (y == 0)
                {
                    result = x;                
                }
                else
                {
                    result = x * 10;
                    for (int i = 1; i < y; i++)
                    {
                        result *= 10;
                    }
                }            
                return result;
            }
}