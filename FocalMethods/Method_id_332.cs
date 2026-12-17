using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_332
{
    /// <summary>
        /// Calculate Chebyshev distance for two N-Dimensional points.
        /// </summary>
        /// <param name="point1">First N-Dimensional point.</param>
        /// <param name="point2">Second N-Dimensional point.</param>
        /// <returns>Calculated Chebyshev distance.</returns>
        public static double Distance(double[] point1, double[] point2)
        {
            if (point1.Length != point2.Length)
            {
                throw new ArgumentException("Both points should have the same dimensionality");
            }
    
            // distance = max(|x1-y1|, |x2-y2|, ..., |xn-yn|)
            return point1.Zip(point2, (x1, x2) => Math.Abs(x1 - x2)).Max();
        }
}