using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_304
{
    public int factorial(int n)
            {
                if (n == 0)
                {
                    return 1;
                }
                else
                {
                    return factorial(n - 1) * n;
                }
            }
}