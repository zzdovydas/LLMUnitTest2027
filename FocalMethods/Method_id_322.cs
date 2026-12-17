using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_322
{
    /// <summary>
        ///    Compute the SoftMax function.
        ///    The SoftMax function is defined as:
        ///    softmax(x_i) = exp(x_i) / sum(exp(x_j)) for j = 1 to n
        ///    where x_i is the i-th element of the input vector.
        ///    The elements of the output vector are the probabilities of the input vector, the output sums up to 1.
        /// </summary>
        /// <param name="input">The input vector of real numbers.</param>
        /// <returns>The output vector of real numbers.</returns>
        public static double[] Compute(double[] input)
        {
            if (input.Length == 0)
            {
                throw new ArgumentException("Array is empty.");
            }
    
            var exponentVector = new double[input.Length];
            var sum = 0.0;
            for (var index = 0; index < input.Length; index++)
            {
                exponentVector[index] = Math.Exp(input[index]);
                sum += exponentVector[index];
            }
    
            for (var index = 0; index < input.Length; index++)
            {
                exponentVector[index] /= sum;
            }
    
            return exponentVector;
        }
}