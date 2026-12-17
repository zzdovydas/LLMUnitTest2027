using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_460
{
    //calculate greatest common factor
        public static int Gcd(int x, int y)
        {
            int gcd = Math.Min(x, y); //pick the minimum of width and height
            while (gcd > 0)
            {
                if (x % gcd == 0 && y % gcd == 0) break; //loop until we find the nearest factor that divides x and y
                gcd--;
            }
            return gcd;
        }
}