using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_344
{
    /// <summary>
        ///     Computes the sum found by the algorithm.
        /// </summary>
        /// <param name="number">The number for which the sum will be found.</param>
        /// <returns>Sum.</returns>
        public static int GetSum(string number)
        {
            var sum = 0;
            for (var i = 0; i < number.Length; i++)
            {
                var d = number[i] - '0';
                d = (i + number.Length) % 2 == 0
                    ? 2 * d
                    : d;
                if (d > 9)
                {
                    d -= 9;
                }
    
                sum += d;
            }
    
            return sum;
        }
}