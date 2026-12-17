using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_398
{
    public static int FindCharacterBinary(int m, int k, int n)
        {
            var result = Convert.ToString(m, 2);
            for (var i = 0; i < n; i++)
            {
                var iteration = "";
                foreach (var c in result)
                {
                    iteration += c == '0' ? "01" : "10";
                }
                result = iteration;
            }
            return Convert.ToInt32(result.Substring(k, 1));
        }
}