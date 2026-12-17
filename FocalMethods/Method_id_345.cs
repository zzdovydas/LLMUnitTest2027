using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_345
{
    /// <summary>
        /// Calculates the smallest difference between criteria of input decisions.
        /// </summary>
        /// <param name="arr1">Criterias of the first decision.</param>
        /// <param name="arr2">Criterias of the second decision.</param>
        /// <returns>Values that represent the smallest difference between criteria of input decisions.</returns>
        public decimal GetMinimalPairwiseDifference(List<decimal> arr1, List<decimal> arr2)
        {
            decimal min = decimal.MaxValue;
            if (arr1.Count == arr2.Count)
            {
                for (int i = 0; i < arr1.Count; i++)
                {
                    decimal difference = arr1[i] - arr2[i];
                    if (min > difference)
                    {
                        min = difference;
                    }
                }
            }
    
            return min;
        }
}