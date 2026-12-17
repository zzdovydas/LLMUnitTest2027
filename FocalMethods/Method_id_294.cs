using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_294
{
    public static string ReverseStringOp(string p_strInput)
        {
            StringBuilder _result = new StringBuilder();
    
            for (int i = p_strInput.Length - 1; i >= 0; i--)
                _result.Append(p_strInput[i]);
    
            return _result.ToString();
        }
}