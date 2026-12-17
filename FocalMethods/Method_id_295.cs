using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_295
{
    public static string ReverseStringInSentenceOp(string p_strInput)
        {
            StringBuilder _result = new StringBuilder();
    
            string[] words = p_strInput.Split(' ');
    
            foreach (string word in words)
            {
                for (int i = word.Length - 1; i >= 0; i--)
                    _result.Append(word[i]);
                _result.Append(' ');
            }
    
            return _result.ToString().Substring(0, _result.Length - 1);
        }
}