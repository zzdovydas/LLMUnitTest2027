using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_236
{
    public static string IsLessThan(string strTestValue, string strControlName, decimal decMax)
            {
    
                decimal decTestNumber = Convert.ToDecimal(strTestValue);
                string strMessage = "";
                if (decTestNumber >= decMax || decTestNumber > decMax)
                {
                    strMessage += strControlName + " must be less than " + decMax + ".\n";
                }
                return strMessage;
            }
}