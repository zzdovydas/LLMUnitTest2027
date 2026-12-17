using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_510
{
    public static string Encode(string input)
        {
            var sb = new StringBuilder();
    
            for (var i = 0; i < input.Length; i++)
            {
                var count = 1;
                while (i < input.Length - 1 && input[i] == input[i + 1])
                {
                    count++;
                    i++;
                }
    
                sb.Append(input[i] + count.ToString());
            }
    
            return sb.ToString();
        }
}