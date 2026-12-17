using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_61
{
    public static bool IsPalindrome(string value)
            {
                int min = 0;
                int max = value.Length - 1;
    
                while (true)
                {
                    if (min > max)
                        return true;
    
                    char a = value[min];
                    char b = value[max];
    
                    if (char.ToLower(a) != char.ToLower(b))
                        return false;
    
                    min++;
                    max--;
                }
            }
}