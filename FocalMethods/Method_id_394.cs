using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_394
{
    public static int[] selectionSort(int[] array)
        {
            int length = array.Length;
            for (int i = 0; i < length; i++)
            {
                int min = i;
                int temp = array[i];
                for (int j = i + 1; j < length; j++)
                {
                    if (array[j] < array[min])
                    { //Searching min value and it's index
                        min = j;
                    }
                }
                
                array[i] = array[min];
                array[min] = temp;
            }
            return array;
        }
}