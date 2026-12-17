using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_449
{
    public static bool CheckIfAnagram(string s1, string s2)
            {
                char[] c1 = s1.ToLower().ToCharArray();
                char[] c2 = s2.ToLower().ToCharArray();
    
                Array.Sort(c1);
                Array.Sort(c2);
    
                s1 = new string(c1);
                s2 = new string(c2);
    
                if (s1 == s2)
                {
                    return true;
                }
                return false;
            }
}