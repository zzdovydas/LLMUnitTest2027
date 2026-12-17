using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_455
{
    public static string ReverseTheString(string s)
            {
                int len = s.Length;
                string reverse = "";
                for (int i = len - 1; i >= 0; i--)
                {
                    reverse += s[i];
                }
                return reverse;
            }
}