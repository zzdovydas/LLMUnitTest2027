using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_26
{
    public static void Sort(int[] inputArray)
            {
                bool isSorted = true;
                int temp;
    
                while (true)
                {
                    isSorted = true;
                    for (int i = 1; i < inputArray.Length; i++)
                    {
                        if (inputArray[i-1] > inputArray[i])
                        {
                            isSorted = false;
                            temp = inputArray[i - 1];
    
                            inputArray[i - 1] = inputArray[i];
                            inputArray[i] = temp;
                        }
                    }
    
                    if (isSorted)
                    {
                        break;
                    }
                }
            }
}