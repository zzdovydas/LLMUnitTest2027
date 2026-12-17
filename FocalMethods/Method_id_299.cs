using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_299
{
    public static string GetFirstLetterCapitalOp(string p_strInput)
        {
            if (string.IsNullOrEmpty(p_strInput))
                return string.Empty;
    
            string _temp = p_strInput.Trim();
            string[] _words = p_strInput.Split(" ");
    
            StringBuilder _result = new StringBuilder();
    
            foreach (string _word in _words)
                _result.Append(_word.Substring(0, 1).ToUpper() + " ");
    
            return _result.ToString(0, _result.Length - 1);
        }
}