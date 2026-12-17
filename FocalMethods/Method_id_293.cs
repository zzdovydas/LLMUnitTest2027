using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_293
{
    public static string RemoveDupCharsOp(string p_strInput)
        {
            HashSet<char> usedChars = new HashSet<char>();
            StringBuilder _result = new StringBuilder();
    
            foreach (char @char in p_strInput)
                if (usedChars.Add(@char))
                    _result.Append(@char);
    
            return _result.ToString();
        }
}