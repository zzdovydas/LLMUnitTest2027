using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_486
{
    public int SmallestNumber(int startIndex, int[] array)
            {
                int smallestNumber = 0;
    
                if (array[startIndex] < array[startIndex + 1])
                    smallestNumber = array[startIndex];
                else
                    smallestNumber = array[startIndex + 1];
    
                if (smallestNumber > array[startIndex + 2])
                    smallestNumber = array[startIndex + 2];
    
                return smallestNumber;
            }
}