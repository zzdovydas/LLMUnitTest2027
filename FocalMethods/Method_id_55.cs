using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_55
{
    static (bool, int) IsPalindrome(string str)
            {
                int len = str.Length;
                var sb = new StringBuilder();
                
                if (len <= 1) return (true, len);
                else
                {
                    string test = str.ToLower();
                    foreach (char ch in test)
                    {
                        if (!char.IsWhiteSpace(ch) && !char.IsPunctuation(ch))
                            sb.Append(ch);                  
                    }
                    test = sb.ToString();
                    var rev = new string(test.Reverse().ToArray());
                    return test.Equals(rev) == true ? (true, len) : (false, 0);
                }          
            }
}