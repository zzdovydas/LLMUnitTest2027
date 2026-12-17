using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_506
{
    public static int Search(int[] arr, int target) {
            // Iterate through each element in the array
            for (int i = 0; i < arr.Length; i++) {
                // Check if the current element is equal to the target element
                if (arr[i] == target) {
                    // Return the index of the target element
                    return i;
                }
            }
            // If the target element is not found, return -1
            return -1;
        }
}