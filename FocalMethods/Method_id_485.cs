using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_485
{
    public bool CheckThreeIndicesAligned(int startIndex, int[] array)
            {
                int endIndex = startIndex + 2;
                int limit = endIndex < array.Length ? endIndex : array.Length - 1;
    
                for (int scanIndex = startIndex; scanIndex < limit; scanIndex++)
                {
                    if (array[scanIndex] > array[scanIndex + 1])
                    {
                        return false;
                    }
                }
    
                return true;
            }
}