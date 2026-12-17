using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_56
{
    public bool IsPalindrome(int number)
            {
                string numberToString = number.ToString();
                string numberReversed = string.Join("", numberToString.Reverse<char>().ToArray());
                return (numberReversed.Equals(numberToString) ? true : false);
            }
}