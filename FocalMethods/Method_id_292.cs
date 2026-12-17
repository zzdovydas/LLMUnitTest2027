using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_292
{
    public static string FindDupCharsOp(string p_strInput)
        {
            HashSet<char> dupChars = new HashSet<char>();
    
            for (int i = 1; i < p_strInput.Length; i++)
                if (p_strInput.Substring(i).IndexOf(p_strInput[i - 1]) != -1)
                    dupChars.Add(p_strInput[i - 1]);
    
            StringBuilder _result = new StringBuilder();
    
            foreach (char @char in dupChars)
                _result.Append(@char);
    
            return _result.ToString();
        }
}