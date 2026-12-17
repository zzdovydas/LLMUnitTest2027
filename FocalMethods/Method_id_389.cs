using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_389
{
    public static String reverseStringRecursively(string str)
        {
            if (str.Length == 0)
            {
                return "";
            }
            return reverseStringRecursively(str.Substring(1)) + str[0];
        }
}