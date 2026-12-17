using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_463
{
    //check if number is prime
        public static bool CheckNumber(int number)
        {
            if (number < 2) return false; //return false if number less than 2
            for (int i = 2; i <= Math.Sqrt(number); i++) //check all numbers before square root of checked number (instead of checking all the numbers before it so big O reduced from n to sqrt n)
                if (number % i == 0) return false; //if number divides the checked number then it's not prime
            return true; //no number that divides the checked number found so it's prime
        }
}