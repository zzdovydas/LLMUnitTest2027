using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_407
{
    public static int CountGaps(string s)
            {
                int res = 0;
                bool prevIsGap = false;
                for (int i = 0; i < s.Length; i++)
                {
                    if (s[i] == '-')
                    {
                        if (!prevIsGap)
                        {
                            prevIsGap = true;
                            res++;
                        }
                    }
                    else
                    {
                        prevIsGap = false;
                    }
                }
                return res;
            }
}