using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_275
{
    //it returns true if string format matches number otherwise it returns false.
        public static bool chechIfNumber(string str)
        {
            for (int i = 0; i < str.Length; i++)
            {
                int code = str[i];
                if (code < 48 || code > 57)
                {
                    return false;
                }
            }
            return true;
        }
}