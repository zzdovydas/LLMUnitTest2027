using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_318
{
    /// <summary>
        ///     Checks if a number is a perfect cube or not.
        /// </summary>
        /// <param name="number">Number to check.</param>
        /// <returns>True if is a perfect cube; False otherwise.</returns>
        public static bool IsPerfectCube(int number)
        {
            if (number < 0)
            {
                number = -number;
            }
    
            var cubeRoot = Math.Round(Math.Pow(number, 1.0 / 3.0));
            return Math.Abs(cubeRoot * cubeRoot * cubeRoot - number) < 1e-6;
        }
}