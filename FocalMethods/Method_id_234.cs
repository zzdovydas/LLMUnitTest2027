using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_234
{
    public static string IsWithinRange(string strTestValue, string strControlName, decimal decMin, decimal decMax)
            {
    
                decimal decTestNumber = Convert.ToDecimal(strTestValue);
                string strMessage = "";
                if (decTestNumber < decMin || decTestNumber > decMax)
                {
                    strMessage += strControlName + " must be between " + decMin + " and " + decMax + " per order.\n";
                }
                return strMessage;
            }
}