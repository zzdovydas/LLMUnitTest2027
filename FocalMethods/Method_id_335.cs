using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_335
{
    /// <summary>
        /// Calculate Minkowski distance for two N-Dimensional points.
        /// </summary>
        /// <param name="point1">First N-Dimensional point.</param>
        /// <param name="point2">Second N-Dimensional point.</param>
        /// <param name="order">Order of the Minkowski distance.</param>
        /// <returns>Calculated Minkowski distance.</returns>
        public static double Distance(double[] point1, double[] point2, int order)
        {
            if (order < 1)
            {
                throw new ArgumentException("The order must be greater than or equal to 1.");
            }
    
            if (point1.Length != point2.Length)
            {
                throw new ArgumentException("Both points should have the same dimensionality");
            }
    
            // distance = (|x1-y1|^p + |x2-y2|^p + ... + |xn-yn|^p)^(1/p)
            return Math.Pow(point1.Zip(point2, (x1, x2) => Math.Pow(Math.Abs(x1 - x2), order)).Sum(), 1.0 / order);
        }
}