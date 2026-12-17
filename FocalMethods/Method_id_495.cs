using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_495
{
    /// <summary>
            ///  Using the SectionSortedDescending() method, we see if the anomoly has an order in a descending fashion.
            ///  By checking this, we know that it is not fragmented, and block that needs to placed in the right order, by reversing 
            /// </summary>
            /// <param name="array"></param>
            /// <param name="beginning"></param>
            /// <param name="ending"></param>
            /// <returns></returns>
            public bool SectionSortedDescending(int[] array, int beginning, int ending)
            {
                for (int index = ending; index > beginning; index--)
                {
                    if (array[index - 1] < array[index])
                    {
                        return false;
                    }
                }
    
                return true;
            }
}