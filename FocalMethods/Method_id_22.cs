using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_22
{
    int[] BubbleSort(int[] param)
            {
                for (int i = 0; i < param.Length; i++)
                {
                    for (int j = 0; j < i; j++)
                    {
                        if (param[j] > param[i])
                        {
                            int temp = param[j];
                            param[j] = param[i];
                            param[i] = temp;
                        }
                    }
                }
                return param;
            }
}