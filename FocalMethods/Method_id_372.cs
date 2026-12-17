using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_372
{
    /// <summary>
        ///     Converts the fractional part of source number.
        /// </summary>
        public static string ConvertFraction(string srcNumber,
            string srcBaseChars,
            string dstBaseChars, int maxPrecision)
        {
            if (string.IsNullOrEmpty(srcNumber)) return string.Empty;
    
            var srcBase = srcBaseChars.Length;
            var dstBase = dstBaseChars.Length;
    
            if (srcBase <= 1) throw new Exception("Invalid source base length.");
    
            if (dstBase <= 1) throw new Exception("Invalid destination base length.");
    
            decimal base10Result = 0;
            //convert to base 10
            //move from most significant numbers to least
            for (var i = 0; i < srcNumber.Length; i++)
                //eg. 1 * 1/(2^1) 
                base10Result += srcBaseChars.IndexOf(srcNumber[i])
                                * (decimal)(1 / Math.Pow(srcBase, i + 1));
    
            var result = new StringBuilder();
            //now convert to target base
            while (base10Result != 0 && maxPrecision > 0)
            {
                base10Result = base10Result * dstBase;
                result.Append(dstBaseChars[(int)Math.Floor(base10Result)]);
                base10Result -= Math.Floor(base10Result);
                maxPrecision--;
            }
    
            return result.ToString();
        }
}