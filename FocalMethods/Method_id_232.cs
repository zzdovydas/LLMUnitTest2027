using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_232
{
    public static string IsInteger(string strTestValue, string strControlName)
            {
                string strMessage = "";
                if (!Int64.TryParse(strTestValue, out _))
                {
                    strMessage += strControlName + " must be a valid integer value.\n";
                }
                return strMessage;
            }
}