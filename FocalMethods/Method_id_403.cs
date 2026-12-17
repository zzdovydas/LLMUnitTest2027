using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_403
{
    /// <summary>
            /// Calculates Balloon Loan Payment from Present Value, Balloon Amount, Rate Per Period and Number of Periods
            /// </summary>
            /// <param name="presentValue">Present Value</param>
            /// <param name="balloonAmount">Balloon Amount</param>
            /// <param name="ratePerPeriod">Rate Per Period</param>
            /// <param name="numberOfPeriods">Number of Periods</param>
            /// <returns>Decimal value for Balloon Loan Payment</returns>
            public static decimal CalcBalloonLoanPayment(decimal presentValue, decimal balloonAmount, decimal ratePerPeriod, decimal numberOfPeriods)
            {
                decimal pvOfPeriodicPayments = (presentValue - (balloonAmount / (decimal)Math.Pow((double)(1 + ratePerPeriod), (double)numberOfPeriods)));
                decimal annuityPaymentFactor = (ratePerPeriod / (1 - (decimal)Math.Pow((double)(1 + ratePerPeriod), (double)-numberOfPeriods)));
                return (pvOfPeriodicPayments * annuityPaymentFactor);
            }
}