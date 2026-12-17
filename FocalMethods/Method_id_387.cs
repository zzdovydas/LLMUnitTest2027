using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_387
{
    //O(n)
        public static int fibonacciRecursivelyEfficient(int n, int val, int prev)
        {
            if (n == 0)
            {
                return prev;
            }
            if (n == 1)
            {
                return val;
            }
            return fibonacciRecursivelyEfficient(n - 1, val + prev, val);
        }
}