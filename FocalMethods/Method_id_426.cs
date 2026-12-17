using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_426
{
    public static int BinarySearchRecursiveAux(int[] arr, int num, int low, int high) 
        {
            int mid =  (low + high) / 2;
            
            if(low >= high) return -1;
    
            if (num < arr[mid])
            {
                return BinarySearchRecursiveAux(arr, num, low, mid - 1);
            }
            else if (num > arr[mid])
            {
                return BinarySearchRecursiveAux(arr, num, mid + 1, high);
            }
            else
            {
                return mid;
            }
        }
}