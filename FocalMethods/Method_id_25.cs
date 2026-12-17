using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_25
{
    int[] Merger(int[] param1, int[] param2)
            {
                int[] param = new int[param1.Length + param2.Length];
                int i = 0;
                int j = 0;
                int l = 0;
                while (i < param1.Length && j < param2.Length)
                {
                    if (param1[i] < param2[j])
                    {
                        param[l] = param1[i];
                        i++;
                        l++;
                    }
                    else
                    {
                        param[l] = param2[j];
                        j++;
                        l++;
                    }
                }
                if (i < param1.Length)
                {
                    while (l < param.Length)
                    {
                        param[l] = param1[i];
                        l++;
                        i++;
                    }
                }
                if (j < param2.Length)
                {
                    j += 1;
                    l += 1;
                    while (l < param.Length)
                    {
                        param[l] = param2[j];
                    }
                }
                return param;
            }
}