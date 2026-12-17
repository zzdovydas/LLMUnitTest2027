using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_63
{
    public static bool IsPalindrome2(string s)
            {
                //Null, empty or the string only has one character, is not a palindrome
                if (s == null || s.Length < 2)
                {
                    return false;
                }
                //Change all capital letters to lowercase
                string str = s.ToLower();
                
                //Remove all the space, punctuation, and word dividers
                string[] separator = { " ", ",", ".", "?", "!",";", ":", 
                                     "(", ")", "'", "\"", "â", "â", "â", "â", 
                                     "-", "_", "â" };
    
                foreach (var a in separator)
                {
                    str = str.Replace(a, "");
                }
    
                //Recheck empty or only has one character after clean
                if (str.Length < 2)
                {
                    return false;
                }
    
                //Get the reverse string
                var temp1 = str.ToCharArray();
                Array.Reverse(temp1);
                string reversedString = new string(temp1);
    
                return str == reversedString;
            }
}