using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_319
{
    /// <summary>
        ///     Checks if a number is a perfect cube or not using binary search.
        /// </summary>
        /// <param name="number">Number to check.</param>
        /// <returns>True if is a perfect cube; False otherwise.</returns>
        public static bool IsPerfectCubeBinarySearch(int number)
        {
            if (number < 0)
            {
                number = -number;
            }
    
            int left = 0;
            int right = number;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                int midCubed = mid * mid * mid;
                if (midCubed == number)
                {
                    return true;
                }
                else if (midCubed < number)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }
    
            return false;
        }
}