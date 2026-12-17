using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_409
{
    public static int[] SubstringPositions(string s, string sub)
            {
                int pos = -1;
                var list = new List<int>();
                do
                {
                    pos = s.IndexOf(sub, pos + 1);
                    if (pos >= 0)
                        list.Add(pos);
    
                } while (pos != -1);
                return list.ToArray();
            }
}