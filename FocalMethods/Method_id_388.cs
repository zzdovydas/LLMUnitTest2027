using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_388
{
    //O(n)
        public static int fibonacciIteratively(int n)
        {
            if (n == 0)
            {
                return 0;
            }
            int result = 1;
            int lastNumber = 0;
            int temp;
            for (int i = 1; i < n; i++)
            {
                temp = result;
                result += lastNumber;
                lastNumber = temp;
            }
            return result;
        }
}