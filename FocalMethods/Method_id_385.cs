using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_385
{
    public static int FindFirstRecurringChar(int[] arr)
        {
            Hashtable h = new Hashtable();
            for (int i = 0; i < arr.Length; i++)
            {
                if(h.ContainsKey(arr[i]))
                {
                    return arr[i];
                }
                h[arr[i]] = arr[i];
            }
            return 0;
        }
}