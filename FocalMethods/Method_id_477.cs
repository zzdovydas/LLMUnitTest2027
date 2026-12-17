using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_477
{
    public void SubtractElements(int[] array, int number)
            {
                for (int index = 0; index < array.Length; index++)
                {
                    if (array[index] > 0) // we don't need to substract everything, just those more than 0;
                    {
                        array[index] = array[index] - number; // doing the calculation here
                    }
                }
            }
}