using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_365
{
    /// <summary>
        /// Initializes a matrix of distances between two string representations.
        ///
        /// This method creates a matrix of distances where the dimensions are one larger
        /// than the input strings. The first row of the matrix represents the distances
        /// when the left string is empty, and the first column represents the distances
        /// when the right string is empty. The values in the first row and first column
        /// are the lengths of the corresponding strings.
        ///
        /// The matrix is used by the Damerau-Levenshtein algorithm to calculate the
        /// minimum number of single-character edits (insertions, deletions, or substitutions)
        /// required to change one word into the other.
        /// The matrix is initialized with dimensions one larger than the input strings.
        /// The first row of the matrix represents the distances when the left string is empty.
        /// The first column of the matrix represents the distances when the right string is empty.
        /// The values in the first row and first column are the lengths of the corresponding strings.
        /// Initializes a matrix of distances between two strings representations.
        /// </summary>
        /// <param name="leftSize">The size of the left string.</param>
        /// <param name="rightSize">The size of the right string.</param>
        /// <returns>A matrix of distances.</returns>
        public static int[,] InitializeDistanceArray(int leftSize, int rightSize)
        {
            // Initialize a matrix of distances with dimensions one larger than the input strings.
            var matrix = new int[leftSize + 1, rightSize + 1];
    
            // Set the values in the first row to the lengths of the left string.
            // This represents the distance when the left string is empty.
            for (var i = 1; i < leftSize + 1; i++)
            {
                matrix[i, 0] = i;
            }
    
            // Set the values in the first column to the lengths of the right string.
            // This represents the distance when the right string is empty.
            for (var i = 1; i < rightSize + 1; i++)
            {
                matrix[0, i] = i;
            }
    
            // Return the initialized matrix of distances.
            return matrix;
        }
}