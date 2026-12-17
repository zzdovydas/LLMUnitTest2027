using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_64
{
    public static bool IsPalindrome(string s)
        {
            //Null, empty or the string only has one character, is not a palindrome
            if (s == null || s.Length < 2)
            {
                return false;
            }

            //Change all capital letters to lowercase
            string str = s.ToLower();

            //Remove all the space, punctuation, and word dividers
            char[] separator = { ' ', ',', '.', '?', '!',';', ':', '(', ')', '\'', '\"', '’', '‘', '”', '“', '-', '_', '—' };
            string[] str1 = str.Split(separator);
            str = "";

            for (var i = 0; i < str1.Length; i++)
            {
                str += str1[i];
            }

            //Recheck empty or only has one character after remove the space, punctuation, and word dividers
            if (str.Length < 2)
            {
                return false;
            }

            //Check characters of the treated str from forward with backward
            int mid = str.Length / 2;
            for (var i = 0; i < mid; i++)
            {
                if (str.Substring(i, 1) != str.Substring((str.Length - 1 - i), 1))
                {
                    return false;
                }
            }
            return true;
        }
}