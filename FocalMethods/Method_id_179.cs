using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_179
{
    public static string GetMiddleChar(string theString)
            {
                string middleChar = string.Empty;
                if (theString.Length % 2 != 0)
                {
                    char midCh = theString[theString.Length / 2];
                    middleChar=midCh.ToString();
                }
                else
                {
                    for (int i = 1; i <= theString.Length; i++)
                    {
                        if (i==theString.Length/2-1||i==theString.Length/2)
                        {
                            middleChar += theString[i];
                        }
                    }
                }
                    return middleChar;
            }
}