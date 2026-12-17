using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_405
{
    public static Decimal HammingDistance(string a, string b)
            {
                if (a.Length != b.Length)
                {
                    throw new Exception("Cannot compute Hamming distance - strings have different length");
                }
    
                Decimal distance = 0;
                for (int i = 0; i < a.Length; i++)
                {
                    if (a[i] != b[i])
                    {
                        distance++;
                    }
                }
                return distance;
            }
}