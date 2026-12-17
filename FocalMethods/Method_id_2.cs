using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_2
{
    public string unaryCalculate(string operate, string operand, int maxOutputSize = 8)
            {
                switch (operate)
                {
                    case "â":
                        {
                            double result;
                            string[] parts;
                            int remainLength;
    
                            result = Math.Sqrt(Convert.ToDouble(operand));
                            // split between integer part and fractional part
                            parts = result.ToString().Split('.');
                            // if integer part length is already break max output, return error
                            if (parts[0].Length > maxOutputSize)
                            {
                                return "E";
                            }
                            // calculate remaining space for fractional part.
                            remainLength = maxOutputSize - parts[0].Length - 1;
                            // trim the fractional part gracefully. =
                            return result.ToString("N" + remainLength);
                        }
                    case "1/x":
                        if(operand != "0")
                        {
                            double result;
                            string[] parts;
                            int remainLength;
    
                            result = (1.0 / Convert.ToDouble(operand));
                            // split between integer part and fractional part
                            parts = result.ToString().Split('.');
                            // if integer part length is already break max output, return error
                            if (parts[0].Length > maxOutputSize)
                            {
                                return "E";
                            }
                            // calculate remaining space for fractional part.
                            remainLength = maxOutputSize - parts[0].Length - 1;
                            // trim the fractional part gracefully. =
                            return result.ToString("N" + remainLength);
                        }
                        break;
                }
                return "E";
            }
}