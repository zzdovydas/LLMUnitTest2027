using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_431
{
    /// <summary>
            /// Russian peasant 
            /// </summary>
            public static long Bitwise(long x, long y)
            {
                var result = (long)0;
    
                while (y != 0)
                {
                    if ((y & 01) != 0)
                        result += x;
    
                    x <<= 1;
                    y >>= 1;
                }
    
                return result;
            }
}