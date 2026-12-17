using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_496
{
    /// <summary>
            /// This method checks if it is sorted
            /// </summary>
            /// <param name="array"></param>
            /// <param name="starting_point"></param>
            /// <returns></returns>
            public bool Sorted(int[] array, int starting_point)
            {
                for (int index = 0; index < array.Length - 1; index++)
                {
                    if (array[index] > array[index + 1])
                    {
                        return false;
                    }
                }
    
                return true;
            }
}