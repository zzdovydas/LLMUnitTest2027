using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_180
{
    public static double GetFactorial(int number)
            {
                double factorial = 1;
                if (number == 0)
                {
                    factorial = 1;
                }
                else
                {
    
                    for (int i = 1; i <= number; i++)
                    {
                        factorial *= i;
                    }
                }
                return factorial;
            }
}