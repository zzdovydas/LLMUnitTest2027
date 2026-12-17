using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_436
{
    //<summary>
            // A function that returns number of one's(1) in a binary number
            //</summary>
            //<param name="a">binary number e.g(011)</param>
            public static int numSetBits(long a)
            {
                int count = 0;
                while(a>0)
                {
                    int rem = Convert.ToInt32(a%10);
                    if(rem !=0)
                    {
                        count++;
                    }
                    a = a / 10;
                }
                return count;
            }
}