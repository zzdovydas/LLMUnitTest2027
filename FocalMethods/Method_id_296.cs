using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_296
{
    public static string GetWordCountOp(string p_strInput)
        {
            if (string.IsNullOrEmpty(p_strInput))
                return "0";
    
            return p_strInput.Trim().Split(' ').Length.ToString();
        }
}