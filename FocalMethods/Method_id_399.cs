using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_399
{
    public static int MaximumTipCalculator(List<int> orders, List<int> tipsA, List<int> tipsB)
        {
            var countOrders = 0;
            var countA = 0;
            var countB = 0;
            var sumOrders = 0;
            for (var i = 0; i < tipsA.Count; i++)
            {
                if (countOrders >= orders[0])
                {
                    break;
                }
    
                if (countA <= orders[1] && tipsA[i] >= tipsB[i])
                {
                    sumOrders += tipsA[i];
                    countA++;
                    countOrders++;
                    continue;
                }
                if (countB <= orders[2] && tipsA[i] <= tipsB[i])
                {
                    sumOrders += tipsB[i];
                    countB++;
                    countOrders++;
                    continue;
                }
            }
    
            return sumOrders;
        }
}