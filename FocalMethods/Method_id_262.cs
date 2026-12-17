using System;
using System.Numerics;
using System.Text;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class Method_id_262
{
    public static void AssertValuesNotNull(string one, string two)
        {
            if (one == null)
            {
                throw new ArgumentNullException(nameof(one));
            }
    
            if (two == null)
            {
                throw new ArgumentNullException(nameof(two));
            }
        }
}