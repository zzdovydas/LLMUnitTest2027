using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_327
{
    public static double Calculate(double discountRate, List<double> cashFlows)
        {
            if (discountRate < 0)
            {
                throw new ArgumentException("Discount rate cannot be negative");
            }
    
            if (cashFlows.Count == 0)
            {
                throw new ArgumentException("Cash flows list cannot be empty");
            }
    
            double presentValue = cashFlows.Select((t, i) => t / Math.Pow(1 + discountRate, i)).Sum();
    
            return Math.Round(presentValue, 2);
        }
}