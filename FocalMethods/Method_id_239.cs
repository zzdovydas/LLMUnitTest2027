using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_239
{
    public static string IsCorrectCountry(string strTestValue, string strTestControlName, string strAddress1, string strAddress2)
            {
                string strMessage = "";
                strTestValue = strTestValue.Trim();
                strTestValue = strTestValue.ToUpper();
                strAddress1 = strAddress1.ToUpper();
                strAddress2 = strAddress2.ToUpper();
                if (strTestValue != strAddress1 && strTestValue != strAddress2)
                {
                    strMessage += "Order cannot be delivered to " + strTestValue + "\n" + "Orders can only be delivered to either " + strAddress1 + " or " + strAddress2 + ".\n";
                }
                return strMessage;
            }
}