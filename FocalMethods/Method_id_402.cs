using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_402
{
    /// <summary>
            /// Calculates Annual Percentage Yield from Stated Annual Interest Rate and Number of Times Compounded
            /// </summary>
            /// <param name="statedAnnualInterestRate">Stated Annual Interest Rate</param>
            /// <param name="numberOfTimesCompounded">Number of Times Compounded</param>
            /// <returns>Decimal value for Annual Percentage Yield</returns>
            public static decimal CalcAnnualPercentageYield(decimal statedAnnualInterestRate, decimal numberOfTimesCompounded)
            {
                return (decimal)Math.Pow((double)(1 + (statedAnnualInterestRate / numberOfTimesCompounded)), (double)numberOfTimesCompounded) - 1;
            }
}