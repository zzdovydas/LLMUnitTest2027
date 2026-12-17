using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_373
{
    /// <summary>
        ///     Converts the whole part of source number.
        /// </summary>
        public static string ConvertWhole(string srcNumber,
            string srcBaseChars,
            string dstBaseChars)
        {
            if (string.IsNullOrEmpty(srcNumber)) return string.Empty;
    
            var srcBase = srcBaseChars.Length;
            var dstBase = dstBaseChars.Length;
    
            if (srcBase <= 1) throw new Exception("Invalid source base length.");
    
            if (dstBase <= 1) throw new Exception("Invalid destination base length.");
    
            long base10Result = 0;
            var j = 0;
            //convert to base 10
            //move from least to most significant numbers
            for (var i = srcNumber.Length - 1; i >= 0; i--)
            {
                //eg. 1 * 2^0 
                base10Result += srcBaseChars.IndexOf(srcNumber[i])
                                * (long)Math.Pow(srcBase, j);
                j++;
            }
    
            var result = new StringBuilder();
            //now convert to target base
            while (base10Result != 0)
            {
                var rem = (int)base10Result % dstBase;
                result.Insert(0, dstBaseChars[rem]);
                base10Result = base10Result / dstBase;
            }
    
            return result.ToString();
        }
}