using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_440
{
    public static int GCD(int a, int b)
            {
                int smallerNumber = a < b ? a : b;
                int index = 1;
                int biggestDen = 1; //By Default every number is divisible by 1
                while (index < smallerNumber)
                {
                    if (a % (index + 1) == 0 && b % (index + 1) == 0)
                    {
                        biggestDen = ++index;
                    }
                    index++;
                }
                return biggestDen;
            }
}