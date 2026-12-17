using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_493
{
    public void FindAnomoly(int[] array, ref int beginning, ref int ending, ref int length)
            {
                int _temp = beginning; // Here we establish the beginning of the anomoly
                int _value = array[beginning]; // We value of the beginning-anomoly, which we will use to find our end
    
                for (int index = _temp + 1; index < array.Length; index++) // Here in this loop, we are trying to find were the anomoly ends.
                {
                    if (array.Length <= 2)
                    {
                        // this has been placed here to deal array that array very small, know that, at this size, by default the end in will be the last element.
                        ending = index;
                        break;
                    }
                    else if (array.Length > 2 && _value < array[index])
                    {
                        // We move through the array looking for correct location where the benginning of the anomoly should actually be placed.
                        // By doing this, we figure out where the anomoly is located. 
                        ending = index - 1; // we assign the location where the end of the anomoly is reached
                        break;
                    }
                    else if (index == array.Length - 1)
                    {
                        ending = index;
                        break;
                    }
                }
    
                length = (ending - beginning) + 1; // After aquiring both begiining and end, we calculate the number of elements we are dealing with, thus getting the size.s
            }
}