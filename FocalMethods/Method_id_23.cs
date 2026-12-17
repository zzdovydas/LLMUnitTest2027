using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_23
{
    int[] SelectionSort(int[] param)
            {
                for (int i = 0; i < param.Length - 1; i++)
                {
                    for (int j = i + 1; j < param.Length; j++)
                    {
                        if (param[j] < param[i])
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