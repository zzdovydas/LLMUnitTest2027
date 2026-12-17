using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_298
{
    public static string GetAllSubstringsOp(string p_strInput)
        {
            HashSet<string> _substrings = new HashSet<string>();
    
            for (int i = 0; i < p_strInput.Length; i++)
            {
                for (int j = 0; j < p_strInput.Length - i; j++)
                    _substrings.Add(p_strInput.Substring(i, j + 1));
            }
    
            StringBuilder _result = new StringBuilder();
    
            foreach (string _substring in _substrings)
                _result.Append(_substring + "\n");
    
            return _result.ToString();
        }
}