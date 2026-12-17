using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_280
{
    //it trims zeros at the beginning of number.
        //if the number ful of zero then it return only 0.
        public static string fixZeros(string number)
        {
            string num = number.TrimStart('0');
            if (num == "")
            {
                return "0";
            }
            return num;
        }
}