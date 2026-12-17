using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_439
{
    public static int LCM(int a, int b)
            {
                int indexA = 1;
                int indexB = 1;
                int aMultiple = a;
                int bMultiple = b;
                int LCM = 0;
                while (true)
                {
                    aMultiple = a * indexA;
                    bMultiple = b * indexB;
                    if (aMultiple == bMultiple)
                    {
                        LCM = aMultiple;
                        break;
                    }
                    else if (aMultiple < bMultiple)
                        indexA++;
                    else
                        indexB++;
                }
                return LCM;
            }
}