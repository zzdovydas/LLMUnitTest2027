using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_233
{
    public static string IsDecimal(string strTestValue, string strControlName)
            {
                string strMessage = "";
                if (!Decimal.TryParse(strTestValue, out _))
                {
                    strMessage += strControlName + " must be a valid decimal value.\n";
                }
                return strMessage;
            }
}