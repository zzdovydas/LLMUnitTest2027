using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_395
{
    public static int LongestPalindrom_CheckLength(string s, int left, int right)
        {
            var _left = left;
            var _right = right;
    
            while (_left >= 0 && _right < s.Length && s.Substring(_left, 1) == s.Substring(_right, 1))
            {
                _left--;
                _right++;
            }
            //if (_left <= 0)
            //    _left = 0;
            //else
            //    _left++;
    
            //_right = Math.Min(_right, s.Length);
            return _right - _left - 1;// - (right - left);
        }
}