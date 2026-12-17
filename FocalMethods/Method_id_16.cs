using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_16
{
    public static void Bubble_Sort(int[] bs_arr)
    {
        for (int i = 0; i < bs_arr.Length - 1; i++)
        {
            for (int x = 0; x < bs_arr.Length - i - 1; x++)
            {
                // In each nested for loop iteration check to see if the next element value is lower than the current element value
                // If the next element value is less, then conduct the swap
                if (bs_arr[x] > bs_arr[x + 1])
                {
                    // Here you will swap temp and bs_arr[x]
                    // The temp variable is used to temporarily hold the value of the current element so that it can be swapped
                    int temp = bs_arr[x];
                    bs_arr[x] = bs_arr[x + 1];
                    bs_arr[x + 1] = temp;
                }
            } 
        } 
    }
}