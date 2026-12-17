using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_58
{
    public static bool IsPalindrome(string input)
            {
                bool isItTrue = false;
    
                for(int i=0; i<input.Length; i++)
                {
                    char lastChar = input[input.Length - 1 - i];
                    char firstChar = input[i];
    
                    if (firstChar == lastChar)                
                        isItTrue = true;                
                    else
                    {
                        isItTrue = false;
                        break;
                    }
                }
                return isItTrue;
            }
}