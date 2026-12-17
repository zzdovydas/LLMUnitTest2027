using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_457
{
    public string ReverseWords(string s)
            {
                string[] strArray = s.Split(' ');
                string reversedStr = "";
                for (int i = strArray.Length - 1; i >= 0; i--)
                {
                    reversedStr += strArray[i] + " ";
                }
                return reversedStr;
            }
}