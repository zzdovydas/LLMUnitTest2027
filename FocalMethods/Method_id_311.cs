using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_311
{
    /// <summary>
        ///     Finds the aliquot sum of an integer number.
        /// </summary>
        /// <param name="number">Positive number.</param>
        /// <returns>The Aliquot Sum.</returns>
        /// <exception cref="ArgumentException">Error number is not on interval (0.0; int.MaxValue).</exception>
        public static int CalculateAliquotSum(int number)
        {
            if (number < 0)
            {
                throw new ArgumentException($"{nameof(number)} cannot be negative");
            }
    
            var sum = 0;
            for (int i = 1, limit = number / 2; i <= limit; ++i)
            {
                if (number % i == 0)
                {
                    sum += i;
                }
            }
    
            return sum;
        }
}