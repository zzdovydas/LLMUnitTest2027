using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_425
{
    // Iterative implementation of Binary Search
        public static int BinarySearchIterative(int[] arr, int num) 
        {
            int mid, low, high;
            low = 0;
            high = arr.Length - 1;
            
            while(low <= high) 
            {
                
                mid = (low + high) / 2;
                
                if(num < arr[mid]) 
                {
                    high = mid - 1;
                }
                else if(num > arr[mid]) 
                {
                    low = mid + 1;
                }
                else  
                {
                    return mid;
                }
            }
            return -1;
        }
}