using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_231
{
    public static string IsPresent(string strTestValue, string strControlName)
            {
                string strMessage = "";
                if (strTestValue.Trim() == "")
                {
                    strMessage += strControlName + " is a required field.\n";
                }
                return strMessage;
            }
}