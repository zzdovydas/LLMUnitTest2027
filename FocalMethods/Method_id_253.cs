using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_253
{
    public static bool IsValidDecimal(string input)
        {
            // Trim the trailing 'm' if present
            if (input.EndsWith("m", StringComparison.OrdinalIgnoreCase))
            {
                input = input.Substring(0, input.Length - 1);
            }
    
             bool success = decimal.TryParse(input, out var _);
    
             return success;
        }
}