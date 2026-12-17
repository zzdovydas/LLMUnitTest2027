using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_291
{
    public static string FindUniqueCharsOp(string p_strInput)
        {
            HashSet<char> uniqueChars = new HashSet<char>();
            HashSet<char> usedChars = new HashSet<char>();
    
            for (int i = 0; i < p_strInput.Length; i++)
            {
                if (!uniqueChars.Contains(p_strInput[i]) && !usedChars.Contains(p_strInput[i]))
                    uniqueChars.Add(p_strInput[i]);
                else
                {
                    uniqueChars.Remove(p_strInput[i]);
                    usedChars.Add(p_strInput[i]);
                }
            }
    
            StringBuilder _result = new StringBuilder();
    
            foreach (char @char in uniqueChars)
                _result.Append(@char);
    
            return _result.ToString();
        }
}