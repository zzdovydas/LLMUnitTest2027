using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_9
{
    // This method executes the Bubble Sort Algorithm with a worst case of time complexity (Big O Notation) of O(n^2)
            public static void Bubble_Sort(int [] bs_arr)
            {
                // The for loop will continue until the array is sorted in ascending order.
                // Bubble Sort starts from the beginning of the array each for loop iteration and checks the value
                // of the next element in the array to see if it is less. If it is less, then swap.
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
                        } // End of if
                    } // End of inner for loop
                } // End of outer for loop
            }
}