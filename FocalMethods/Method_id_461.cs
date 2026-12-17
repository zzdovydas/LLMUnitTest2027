using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_461
{
    //function that takes number as string
        public static bool CheckNumber(String number)
        {
            int left = 0; //left start
            int right = number.Length - 1; //right start
    
            //move left and right towards center
            while (left < right)
            {
                if (number[left] != number[right]) return false; //check each digit on both sides and return false if difference found
                left++; //move left to right
                right--; //move right to left
            }
    
            return true; //no differences found
        }
}