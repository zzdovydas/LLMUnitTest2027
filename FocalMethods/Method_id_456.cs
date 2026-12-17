using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_456
{
    public static string ReverseStringRecursively(string s, string reversed, int index)
            {
                if (index < s.Length)
                {
                    reversed += s[s.Length - ++index];
                    return ReverseStringRecursively(s, reversed, index);
                }
                return reversed;
            }
}