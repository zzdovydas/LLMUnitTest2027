using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_424
{
    public static void Sort(int[] arr) 
        {
            int gap = 0;
            while ( gap < arr.Length / 3 ) 
            {
                gap = gap * 3 + 1;
            }
            
            while ( gap > 0 ) {
                // Perform insertion sort on the gap.
                for ( int i = gap; i < arr.Length; i++ ) 
                {
                    int j = i;
                    int tmp = arr[i];
                    // While there exists an inversion on the sub array..
                    while ( j >= gap && arr[j - gap] > tmp )
                    {
                        // .. Shift the elements down..
                        arr[j] = arr[j - gap];
                        j = j - gap;
                    }
                    // .. And set the correct element.
                    arr[j] = tmp;
                    
                }
                gap = ( gap - 1 ) / 3;
            }
        }
}