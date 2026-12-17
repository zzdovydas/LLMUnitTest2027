using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_15
{
    public static void bubbleSort(int []array)
       {
          int n = array.Length;
          for (int i = 0; i < n - 1; i++)
          {
             for(int j = 0; j < n - i - 1; j++)
             {
                if (array[j] > array[j + 1])
                {
                   int temp = array[j];
                   array[j] = array[j + 1];
                   array[j + 1] = temp;
                }
             }
          }
       }
}