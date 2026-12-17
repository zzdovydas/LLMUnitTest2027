using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_235
{
    public static string IsGreaterThan(string strTestValue, string strControlName, decimal decMin)
            {
    
                decimal decTestNumber = Convert.ToDecimal(strTestValue);
                string strMessage = "";
                if (decTestNumber <= decMin)
                {
                    strMessage += strControlName + " must be greater than " + decMin + ".\n";
                }
                return strMessage;
            }
}