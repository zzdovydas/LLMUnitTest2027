using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_310
{
    /// <summary>
        ///    Returns the sum of two integers.
        /// </summary>
        /// <param name="first">First number to add.</param>
        /// <param name="second">Second number to add.</param>
        /// <returns>Sum of the two numbers.</returns>
        public static int CalculateAdditionWithoutArithmetic(int first, int second)
        {
            while (second != 0)
            {
                int c = first & second;      // Carry
                first ^= second;             // Sum without carry
                second = c << 1;            // Carry shifted left
            }
    
            return first;
        }
}