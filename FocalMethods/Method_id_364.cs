using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_364
{
    /// <summary>
        /// Calculates the intersection of two vectors, represented as dictionaries of character frequencies.
        /// </summary>
        /// <param name="leftVector">The vector of the left string.</param>
        /// <param name="rightVector">The vector of the right string.</param>
        /// <returns>A HashSet containing the characters that appear in both vectors.</returns>
        public static HashSet<char> GetIntersection(Dictionary<char, int> leftVector, Dictionary<char, int> rightVector)
        {
            // Initialize a HashSet to store the intersection of the two vectors.
            var intersection = new HashSet<char>();
    
            // Iterate over each key-value pair in the left vector.
            foreach (var kvp in leftVector)
            {
                // If the right vector contains the same key, add it to the intersection.
                if (rightVector.ContainsKey(kvp.Key))
                {
                    intersection.Add(kvp.Key);
                }
            }
    
            return intersection;
        }
}