using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_384
{
    public static void reverseString(string str){
            string result = string.Empty;
            for(int i = str.Length-1; i>= 0; i--){
                result += str[i];
            }
            
            Console.WriteLine(result);
        }
}