using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_337
{
    /// <summary>
        /// This method implements maxmin method of the decision selection. It is based on
        /// the calculation of the least criteria value and comparison of decisions based
        /// on the calculated results.
        /// </summary>
        /// <param name="matrix">Contains a collection of the criteria sets.</param>
        /// <param name="priorities">Contains a set of priorities for each criterion.</param>
        /// <returns>The most effective decision that is represented by a set of criterias.</returns>
        public static List<decimal> MaxMin(List<List<decimal>> matrix, List<decimal> priorities)
        {
            var decisionValues = new List<decimal>();
    
            foreach (var decision in matrix)
            {
                decimal minValue = decimal.MaxValue;
                for (int i = 0; i < decision.Count; i++)
                {
                    decimal result = decision[i] * priorities[i];
                    if (result < minValue)
                    {
                        minValue = result;
                    }
                }
    
                decisionValues.Add(minValue);
            }
    
            decimal bestDecisionValue = decisionValues.Max();
            int bestDecisionIndex = decisionValues.IndexOf(bestDecisionValue);
    
            return matrix[bestDecisionIndex];
        }
}