using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_305
{
    public int GenerateFib(int n)
            {
                if ((n == 0) || (n == 1))
                {
                    return 1;
                }
                return GenerateFib(n - 1) + GenerateFib(n - 2);
            }
}