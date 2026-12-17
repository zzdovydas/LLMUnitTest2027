using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_363
{
    public static int ComputeNewRightValue(string concatStr, int n, int left, int right)
        {
            while (right < n && concatStr[right - left].Equals(concatStr[right]))
            {
                right++;
            }
    
            return right;
        }
}