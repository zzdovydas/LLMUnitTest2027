using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_354
{
    public static void Sort(string[] array, int l, int r, int d, string[] temp)
        {
            if (l >= r)
            {
                return;
            }
    
            const int k = 256;
    
            var count = new int[k + 2];
            for (var i = l; i <= r; i++)
            {
                var j = Key(array[i]);
                count[j + 2]++;
            }
    
            for (var i = 1; i < count.Length; i++)
            {
                count[i] += count[i - 1];
            }
    
            for (var i = l; i <= r; i++)
            {
                var j = Key(array[i]);
                temp[count[j + 1]++] = array[i];
            }
    
            for (var i = l; i <= r; i++)
            {
                array[i] = temp[i - l];
            }
    
            for (var i = 0; i < k; i++)
            {
                Sort(array, l + count[i], l + count[i + 1] - 1, d + 1, temp);
            }
    
            int Key(string s) => d >= s.Length ? -1 : s[d];
        }
}