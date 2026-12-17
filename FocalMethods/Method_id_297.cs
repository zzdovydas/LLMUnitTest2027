using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_297
{
    public static string FindMaxOccurrencesOp(string p_strInput)
        {
            if (string.IsNullOrEmpty(p_strInput))
                return "N/A";
    
            Dictionary<char, int> occurrences = new Dictionary<char, int>();
    
            foreach (char @char in p_strInput)
                if (!@char.Equals(' '))
                {
                    if (occurrences.ContainsKey(@char))
                        occurrences[@char]++;
                    else
                        occurrences.Add(@char, 1);
                }
    
            // Lambda
            int _max = occurrences.Max(x => x.Value);
    
            // Loop
            //int _max = 0;
            //foreach (KeyValuePair<char, int> _pair in occurrences)
            //{
            //    if (_pair.Value > _max)
            //        _max = _pair.Value;
            //}
    
            HashSet<char> _maxChars = new HashSet<char>();
    
            foreach (KeyValuePair<char, int> _pair in occurrences)
            {
                if (_pair.Value == _max)
                    _maxChars.Add(_pair.Key);
            }
    
            StringBuilder _result = new StringBuilder();
            foreach (char @char in _maxChars)
                _result.Append(@char + " ");
    
            string _strResult = _result.ToString();
    
            return _strResult.Substring(0, _strResult.Length - 1) + " (" + _max + ")";
        }
}