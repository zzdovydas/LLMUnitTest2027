using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_469
{
    //function that merges & sorts sub arrays
        public static void merge(int[] array, int low, int high, int mid)
        {
            int i = low; //set iterator starts from low (array left half start)
            int j = mid + 1;  //set iterator starts from mid + 1  (array right half start)
            int[] tempArray = new int[high - low + 1]; //create temp array that used to sort the merged arrays
    
            int k = 0; //temp array index iterator
            //loop i over left sub array and j over right sub array (the array that merged & holds to sub arrays in recursion)
            while (i <= mid && j <= high)
            {
                if (array[i] <= array[j]) tempArray[k] = array[i++]; //if item at i smaller than item at j or equal add i to temp array then increase i
                else tempArray[k] = array[j++];  //if item at j smaller than item at i add i to temp array then increase j
                k++; //increase temp array index iterator
            }
    
            while (i <= mid) tempArray[k++] = array[i++]; //add all remaining items in left array in temp array
    
            while (j <= high) tempArray[k++] = array[j++]; //add all remaining items in right array in temp array
    
            //copy temp array to merged array starting from low index so it become sorted
            i = low;
            for (int r = 0; r < tempArray.Length; r++) array[i++] = tempArray[r];
    
        }
}