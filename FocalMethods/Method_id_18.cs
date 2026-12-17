using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_18
{
    static int[] BubbleSortMin(int[] myArray)
            {
                int temp;
                for (int i = 0; i < myArray.Length; i++)
                {
                    for (int j = i + 1; j < myArray.Length; j++)
                    {
                        if (myArray[i] < myArray[j])
                        {
                            temp = myArray[i];
                            myArray[i] = myArray[j];
                            myArray[j] = temp;
                        }
                    }
                }
                return myArray;
            }
}