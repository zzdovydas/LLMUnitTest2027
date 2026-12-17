using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_306
{
    public void Sort(int[] arr)
            {
                int i, j, key;
                for (i = 1; i < arr.Length; i++)
                {
                    key = arr[i];
                    for (j = i - 1; j > 0 && key < arr[j]; j--)
                    {
                        arr[j + 1] = arr[j];
                    }
                    arr[j + 1] = key;
                }
              
            }
}