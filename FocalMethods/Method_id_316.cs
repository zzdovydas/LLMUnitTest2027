using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_316
{
    /// <summary>
        ///     Performs Modular Exponentiation on b, e, m.
        /// </summary>
        /// <param name="b">Base.</param>
        /// <param name="e">Exponent.</param>
        /// <param name="m">Modulus.</param>
        /// <returns>Modular Exponential.</returns>
        public int ModularPow(int b, int e, int m)
        {
            // initialize result in variable res
            int res = 1;
            if (m == 1)
            {
                // 1 divides every number
                return 0;
            }
    
            if (m <= 0)
            {
                // exponential not defined in this case
                throw new ArgumentException(string.Format("{0} is not a positive integer", m));
            }
    
            for (int i = 0; i < e; i++)
            {
                res = (res * b) % m;
            }
    
            return res;
        }
}