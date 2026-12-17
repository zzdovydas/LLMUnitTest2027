using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_238
{
    public static string IsCorrectState(string strTestValue, string strTestControlName, string strAddress)
            {
                string strMessage = "";
                strTestValue = strTestValue.Trim();
                strTestValue = strTestValue.ToUpper();
                strAddress = strAddress.ToUpper();
                if (strTestValue != strAddress)
                {
                    strMessage += "Order cannot be delivered to " + strTestValue + ". Orders can only be delivered within " + strAddress + " Please enter a valid abbreviation.\n";
                }
    
                return strMessage;
            }
}