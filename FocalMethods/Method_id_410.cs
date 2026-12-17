using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_410
{
    public static string RemoveSubstrings(string s, string[] substrings)
            {
                foreach (var sub in substrings)
                {
                    s = s.Replace(sub, "");
                }
                return s;
            }
}