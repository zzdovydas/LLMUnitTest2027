using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_368
{
    /// <summary>
            /// Generates the initial distance matrix for the given lengths of the two strings.
            /// </summary>
            /// <param name="firstLength">The length of the first string.</param>
            /// <param name="secondLength">The length of the second string.</param>
            /// <returns>The initialized distance matrix.</returns>
            public static int[,] GenerateDistanceMatrix(int firstLength, int secondLength)
            {
                var distanceMatrix = new int[firstLength + 2, secondLength + 2];
    
                for (var i = 0; i <= firstLength; i++)
                {
                    distanceMatrix[i, 0] = i;
                }
    
                for (var j = 0; j <= secondLength; j++)
                {
                    distanceMatrix[0, j] = j;
                }
    
                return distanceMatrix;
            }
}