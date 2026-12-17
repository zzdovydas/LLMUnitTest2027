using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_88
{
    /**
            * Convert the double value to string with given number of decimal places.
            * @param number input number.
            * @param precision the precision (defined number of decimal places).
            * @return The string with rounded double value.
            */
            public static string doubleToString(double number, int precision)
            {
                string start = number.ToString();
                string result = "";
                for (int i = 0; i < start.Length; i++)
                {
                    if (start[i] == '.' || start[i] == ',')
                    {
                        result += start[i];
                        for (int j = i + 1; j < precision + i + 1; j++)
                        {
                            if (j < start.Length)
                            {
                                result += start[j];
                            }
                            else
                            {
                                result += '0';
                            }
                        }
                        break;
                    }
                    result += start[i];
                }
                return result;
            }
}