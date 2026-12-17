using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_177
{
    public static bool IsPasswordConsistOfOnlyLettersAndDigits(string password)
            {
                foreach (char item in password)
                {
                    if (!char.IsLetterOrDigit(item))
                    {
                        return false;
                    }
                }
                return true;
            }
}