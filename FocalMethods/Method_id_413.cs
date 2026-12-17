using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_413
{
    public static string CommonSubstring(List<string> lines)
            {
                int len = lines[0].Length;
                int pos = 0;
                for (int i = 1; i < lines.Count; i++)
                {
                    if (lines[i].Length < len)
                    {
                        len = lines[i].Length;
                        pos = i;
                    }
                }
    
                for (int size = len; size > 0; size--)
                {
                    for (int i = 0; i < len - size + 1; i++)
                    {
                        string sub = lines[pos].Substring(i, size);
                        bool ok = true;
                        for (int l = 0; l < lines.Count; l++)
                        {
                            if (l == pos) continue;
                            if (lines[l].IndexOf(sub) < 0)
                            {
                                ok = false;
                                break;
                            }
                        }
    
                        if (ok)
                            return sub;
                    }
                }
                return "ERROR";
                
                
                //return CommonSubstrings(strings).FirstOrDefault();
            }
}