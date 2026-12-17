using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_500
{
    public static int NumberHigestBirthdayCandles(int[] array)
            {
                switch (array.Length)
                {
                    case 0:
                        return 0;
                    case 1:
                        return 1;
                }
    
                int highestCandlle = array.Max();
                return array.Where(c => c == highestCandlle).Count();
            }
}