using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_178
{
    public static bool IsPasswordHaveEnoughDigits(string password, int minDigits)
            {
                int countOfDigits = 0;
                foreach (char item in password)
                {
                    if (char.IsDigit(item))
                    {
                        countOfDigits++;
                    }
                }
                if (countOfDigits >= minDigits)
                {
                    return true;
                }
                return false;
    
            }
}