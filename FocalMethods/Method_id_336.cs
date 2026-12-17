using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_336
{
    /// <summary>
        /// This method implements the linear method of decision selection. It is based on
        /// the calculation of the "value" for each decision and the selection of the most
        /// valuable one.
        /// </summary>
        /// <param name="matrix">Contains a collection of the criteria sets.</param>
        /// <param name="priorities">Contains a set of priorities for each criterion.</param>
        /// <returns>The most effective decision that is represented by a set of criterias.</returns>
        public static List<decimal> Linear(List<List<decimal>> matrix, List<decimal> priorities)
        {
            var decisionValues = new List<decimal>();
    
            foreach (var decision in matrix)
            {
                decimal sum = 0;
                for (int i = 0; i < decision.Count; i++)
                {
                    sum += decision[i] * priorities[i];
                }
    
                decisionValues.Add(sum);
            }
    
            decimal bestDecisionValue = decisionValues.Max();
            int bestDecisionIndex = decisionValues.IndexOf(bestDecisionValue);
    
            return matrix[bestDecisionIndex];
        }
}