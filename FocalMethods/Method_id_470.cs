using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_470
{
    //function that picks pivot and swap elements around it to make items on left are smaller and right are bigger
        public static int partition(int[] array, int low, int high)
        {
            int midIndex = (low + high) / 2; //mid index
            int pivot = array[midIndex]; //mid pivot value
    
            //loop that swaps items in left and right side until low meet high to make sure that left items smaller than pivot and right items bigger
            while (low <= high)
            {
                while (array[low] < pivot) low++; //as long as current left item is less than pivot move right
                while (array[high] > pivot) high--; //as long as current right item is bigger than pivot move left
    
                //here low found item bigger than pivot on left & high found item less than pivot on right
                //if low isn't bigger than high swap item at low with item at high
                if (low <= high)
                {
                    int temp = array[low];
                    array[low] = array[high];
                    array[high] = temp;
    
                    low++; //move low to right
                    high--; //move high to left
                }
            }
    
            return low; //return low value when low and high meet at pivot
        }
}