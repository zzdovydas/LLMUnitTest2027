using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_418
{
    public static Decimal PartialPermutation(Decimal n, Decimal k, Decimal modula)
            {
                Decimal result = 1;
                for (Decimal i = n - k + 1; i <= n; i++)
                {
                    result *= i;
                    if (modula > 1)
                    {
                        result %= modula;
                    }
                }
                return result;
            }
}