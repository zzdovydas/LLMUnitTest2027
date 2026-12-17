using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_352
{
    /// <summary>
        ///     <para>
        ///         Sorts input array using counting sort algorithm.
        ///     </para>
        ///     <para>
        ///         Time complexity: O(n+k), where k is the range of the non-negative key values.
        ///     </para>
        ///     <para>
        ///         Space complexity: O(n+k), where k is the range of the non-negative key values.
        ///     </para>
        /// </summary>
        /// <param name="array">Input array.</param>
        public void Sort(int[] array)
        {
            if (array.Length == 0)
            {
                return;
            }
    
            var max = array.Max();
            var min = array.Min();
            var count = new int[max - min + 1];
            var output = new int[array.Length];
            for (var i = 0; i < array.Length; i++)
            {
                count[array[i] - min]++;
            }
    
            for (var i = 1; i < count.Length; i++)
            {
                count[i] += count[i - 1];
            }
    
            for (var i = array.Length - 1; i >= 0; i--)
            {
                output[count[array[i] - min] - 1] = array[i];
                count[array[i] - min]--;
            }
    
            Array.Copy(output, array, array.Length);
        }
}