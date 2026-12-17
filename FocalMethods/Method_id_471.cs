using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_471
{
    //sort integer array
        public static void sort(int[] array)
        {
            //loop over array elements
            for (int i = 0; i < array.Length - 1; i++)
            {
                int minIndex = i; //guess that minimum element in array index is i
    
                //loop all element after i to find the minimum element
                for (int j = i + 1; j < array.Length; j++)
                {
                    if (array[j] < array[minIndex]) minIndex = j; //if element found smaller than i holt its index
                }
    
                //swap minimum element with element at i
                int temp = array[minIndex];
                array[minIndex] = array[i];
                array[i] = temp;
            }
        }
}