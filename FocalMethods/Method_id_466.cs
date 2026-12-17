using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_466
{
    //function that searches in int array and returns element index
        public static int Find(int[] array, int target)
        {
            if (array.Length == 0) return -1; //return not found if array is empty
    
            //loop over array and return target index if found
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == target)
                    return i;
            }
    
            return -1; //target not found
        }
}