using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_176
{
    public static bool IsPasswordInCorrectBounds(string password, int minChars, int maxChars)
            {
                int countOfChars = 0;
                for (int i = 0; i < password.Length; i++)
                {
                    countOfChars++;
                }
                if (countOfChars > maxChars || countOfChars < minChars)
                {
                    return false;
                }
                return true;
            }
}