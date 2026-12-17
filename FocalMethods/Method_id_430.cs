using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_430
{
    /// <summary>
            /// Naive multiple - O(n^2)
            /// </summary>
            public static long Naive(long a, long b)
            {
                if (b == 0)
                    return 0;
                if (b == 1)
                    return a;
    
                var c = Naive(a, b / 2);
                return b % 2 == 0 ? 2 * c : 2 * c + a;
            }
}