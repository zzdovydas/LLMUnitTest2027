using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_468
{
    //sort integer array
        public static void sort(int[] array)
        {
            //loop over array and work on the elements before current (starts at 1)
            for (int i = 1; i < array.Length; i++)
            {
                int current = array[i]; //hold current value temporary
                int j = i; //get current index
                //loop backward from current index as long as selected value is less than item
                while (j > 0 && current < array[j - 1])
                {
                    array[j] = array[j - 1]; //shift elements right
                    j--;
                }
                array[j] = current; //loop stopped so insert current at stop index
            }
        }
}