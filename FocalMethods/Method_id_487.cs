using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_487
{
    public bool CheckAligned(int[] array)
            {
                bool perfectAligned = true;
    
                for (int index = 0; index < array.Length - 1; index++)
                {
                    if (array[index] > array[index + 1])
                        return false;
                }
    
                return perfectAligned;
            }
}