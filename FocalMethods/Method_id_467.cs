using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_467
{
    //sort integer array
        public static void Sort(int[] array)
        {
            //swap every two elements until largest element is moved the end of array then repeats again from start
            for (int i = 0; i < array.Length - 1; i++)
            {
    
                bool swapped = false; //swap checker
    
                //loop from start until the bubbled elements in end of array which starts at (arrayEnd-i)
                for (int j = 0; j < array.Length - 1 - i; j++)
                {
                    //if current bigger than next swap
                    if (array[j] > array[j + 1])
                    {
                        int temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;
    
                        swapped = true; //swap happened
                    }
                }
    
                if (!swapped) break; //stops algorithm loop as no item is swapped so all items are sorted
    
            }
        }
}